using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrchardCore.ContentManagement;
using System.Threading.Tasks;

namespace OrchardCore.Cms.Web.Pages;

public class BlogPostsModel : PageModel
{

    private readonly IOrchardHelper _orchardHelper;

    public ContentItem TargetContentItem { get; set; }

    public BlogPostsModel(IOrchardHelper orchardHelper)
    {
        _orchardHelper = orchardHelper;
    }

    public async Task OnGetAsync(string contentItemId)
    {
        if (!string.IsNullOrEmpty(contentItemId))
        {
            TargetContentItem = await _orchardHelper.GetContentItemByIdAsync(contentItemId);
        }
    }

}
