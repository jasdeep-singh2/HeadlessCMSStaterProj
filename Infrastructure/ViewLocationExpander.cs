using Microsoft.AspNetCore.Mvc.Razor;

namespace HeadlessCMSStaterProj.Infrastructure
{
    public class FeatureViewLocationExpander : IViewLocationExpander
    {
        public void PopulateValues(ViewLocationExpanderContext context) { }

        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {            
            if (context.AreaName != null && (context.AreaName.Equals("EPiServer") || context.AreaName.Contains("CMS")))
            {
                return viewLocations;
            }           
            var featureLocations = new[]
            {
                "/Features/{1}/{0}.cshtml",
                "/Features/Shared/{0}.cshtml"
            };           
            return featureLocations.Union(viewLocations);
        }
    }
}
