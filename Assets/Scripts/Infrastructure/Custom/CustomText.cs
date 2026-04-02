using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Infrastructure.Extensions;
using Infrastructure.Services;
using TMPro;
using UniRx;
using Zenject;

namespace Infrastructure.Custom
{
    public class CustomText : TextMeshProUGUI
    {
        private TextData _textData;
        private string[] _params;
        private bool _isSubscribed;
        private LocalizationService _localization;

        [Inject]
        public void Construct(LocalizationService localization)
        {
            _localization = localization;
        }

        public void SetText(TextData textData)
        {
            _textData = textData;
            text = textData.Key;
            
            if (!_isSubscribed)
            {
                _isSubscribed = true;
                _localization.LanguageChanged.SubscribeCommand(OnLanguageChanged).AddTo(gameObject);
            }
            else
                LocalizeText().Forget();
        }

        private void OnLanguageChanged()
        {
            LocalizeText().Forget();
        }

        private async UniTaskVoid LocalizeText()
        {
            if (!string.IsNullOrEmpty(_textData.Key))
            {
                text = await _localization.GetLocalizedText(_textData.Key);
            }
            else if (!string.IsNullOrEmpty(_textData.Format))
            {
                var format = await _localization.GetLocalizedText(_textData.Format);

                var values = new List<string>(_textData.Values.Length);
                foreach (var value in _textData.Values)
                {
                    var localizeValues = await _localization.GetLocalizedText(value);
                    values.Add(localizeValues);
                }

                text = string.Format(format, values.ToArray());
            }
            else
                text = string.Empty;
        }
    }
}