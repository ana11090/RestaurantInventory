using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;

namespace RestaurantInventory 
{
    public static class ThemeManager
    {
        public static JObject LoadThemeConfig(int? theme = 1)
        {
            string themePath;
            if (theme == 2)
                themePath = "themeConfig2.json";
            else
                themePath = "themeConfig.json";

            if (File.Exists(themePath))
            {
                string config = File.ReadAllText(themePath);
                return JObject.Parse(config);
            }
            return null;
        }
    }
}
