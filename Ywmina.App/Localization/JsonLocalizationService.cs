using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.App
{
    using System.Text.Json;

    public class JsonLocalizationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Dictionary<string, Dictionary<string, string>> _translations;

        public JsonLocalizationService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _translations = new Dictionary<string, Dictionary<string, string>>();

            LoadJson("Localization/en.json", "en");
            LoadJson("Localization/de.json", "de");
        }

        private void LoadJson(string path, string culture)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), path);
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                _translations[culture] = dict ?? new Dictionary<string, string>();
            }
        }

        public string GetValue(string key)
        {
            var culture = _httpContextAccessor.HttpContext?.Request.Cookies["culture"] ?? "en";

            if (_translations.ContainsKey(culture) && _translations[culture].ContainsKey(key))
                return _translations[culture][key];

            return _translations["en"].ContainsKey(key) ? _translations["en"][key] : key;
        }
    }

}
