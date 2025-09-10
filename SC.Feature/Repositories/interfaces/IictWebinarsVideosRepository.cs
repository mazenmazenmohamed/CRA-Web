using SC.Feature.Models;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface IictWebinarsVideosRepository
    {
        ICTWebinarsVideosModel GetICTWebinarsVideosList(int page, int PageSize, Item RootItem);
    }
}
