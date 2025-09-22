using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;


namespace Grocery.App.ViewModels
{
    public class ProfileViewModel : BaseViewModel, IDisposable
    {
        private readonly IProfileService _profileService;
    }
}
