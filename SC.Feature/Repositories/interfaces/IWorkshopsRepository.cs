using SC.Feature.Models;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface IWorkshopsRepository
    {
        List<Item> GetTopWorkshopSession(Item root);
        List<Item> GetActiveWorkshopSession(Item root);
        WorkshopsRegisterViewModel GetworkshopsRegisterModel(string workshopId);
        WorkshopsRegisterViewModel WorkshopsRegister(WorkshopsRegisterViewModel model);


    }
}
