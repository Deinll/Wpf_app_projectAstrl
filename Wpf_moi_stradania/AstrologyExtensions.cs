using System.Linq;

namespace Wpf_moi_stradania
{
    public static class AstrologyExtensions
    {
        public static bool IsPlanetSymbol(this string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            string symbols = "☉☽☿♀♂♃♄♅♆♇";
            foreach (var s in symbols)
            {
                if (name.Contains(s)) return true;
            }
            return false;
        }
    }
}