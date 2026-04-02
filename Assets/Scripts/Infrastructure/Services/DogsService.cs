using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Installers;
using Infrastructure.Web.DTO;
using UnityEngine;
using UnityEngine.Networking;

namespace Infrastructure.Services
{
    public class DogsService : IService
    {
        private readonly DogsConfig _config;
        private const string BaseUrl = "https://dogapi.dog/api/v2";

        public DogsService(DogsConfig config)
        {
            _config = config;
        }

        public async UniTask<List<BreedListItem>> GetBreedsAsync(CancellationToken token)
        {
            var url = $"{_config.Uri}/breeds?page[size]={_config.Size}";

            using var request = UnityWebRequest.Get(url);
            await request.SendWebRequest().WithCancellation(token);

            if (request.result != UnityWebRequest.Result.Success)
                throw new Exception($"Dog API breeds request failed: {request.error}");

            var response = JsonUtility.FromJson<DogBreedsListResponse>(request.downloadHandler.text);

            if (response?.data == null)
                throw new Exception("Dog API breeds response is empty");

            var result = new List<BreedListItem>(response.data.Length);

            foreach (var item in response.data)
            {
                if (item == null || item.attributes == null)
                    continue;

                result.Add(new BreedListItem
                {
                    Id = item.id,
                    Name = item.attributes.name
                });
            }

            return result;
        }

        public async UniTask<BreedDetails> GetBreedDetailsAsync(string breedId, CancellationToken token)
        {
            var url = $"{BaseUrl}/breeds/{breedId}";

            using var request = UnityWebRequest.Get(url);
            await request.SendWebRequest().WithCancellation(token);

            if (request.result != UnityWebRequest.Result.Success)
                throw new Exception($"Dog API breed details request failed: {request.error}");

            var response = JsonUtility.FromJson<DogBreedDetailsResponse>(request.downloadHandler.text);

            if (response?.data == null || response.data.attributes == null)
                throw new Exception("Dog API breed details response is empty");

            return new BreedDetails
            {
                Id = response.data.id,
                Name = response.data.attributes.name,
                Description = response.data.attributes.description
            };
        }
    }
    
    public class BreedListItem
    {
        public string Id;
        public string Name;
    }

    public class BreedDetails
    {
        public string Id;
        public string Name;
        public string Description;
    }
}
