using System;

namespace Infrastructure.Web.DTO
{
  [Serializable]
  public class DogBreedsListResponse
  {
    public DogBreedData[] data;
  }

  [Serializable]
  public class DogBreedDetailsResponse
  {
    public DogBreedData data;
  }

  [Serializable]
  public class DogBreedData
  {
    public string id;
    public DogBreedAttributes attributes;
  }

  [Serializable]
  public class DogBreedAttributes
  {
    public string name;
    public string description;
  }
}