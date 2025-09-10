using SC.Feature.Models;
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface IDocumentRepository
    {
        DocumentListViewModel GetDocumentListWithFilter(string q, string focusArea, int page, int PageSize, Item RootItem);
        DocumentListViewModel GetTrainingCourses(string q, string focusArea, int page, int PageSize, Item RootItem);


    }
}