using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealApp.Helpers
{
    public static class ThemeColors
    {
        public static Color Get(string key)
        {
            return Application.Current!.Resources.TryGetValue(key, out var value)
                ? (Color)value
                : Colors.Gray;
        }

        public static void Apply(BindableObject element, BindableProperty property, string name)
        {
            element.SetAppThemeColor(property, Get(name + "Light"), Get(name + "Dark"));
        }
    }
}
