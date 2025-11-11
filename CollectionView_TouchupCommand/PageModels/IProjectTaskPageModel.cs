using CollectionView_TouchupCommand.Models;
using CommunityToolkit.Mvvm.Input;

namespace CollectionView_TouchupCommand.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}