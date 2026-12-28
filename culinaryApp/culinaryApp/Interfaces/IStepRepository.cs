using culinaryApp.Models;

namespace culinaryApp.Interfaces
{
    public interface IStepRepository
    {
        ICollection<Step> GetSteps();
        Step GetStep(int id);
        bool StepExists(int stepId);
        bool CreateStep(Step step);
        bool CreateSteps(ICollection<Step> steps);
        bool UpdateStep(Step step);
        bool DeleteStep(Step step);
        bool DeleteSteps(ICollection<Step> steps);
        int GetOwnerId(int stepId);
        bool Save();
    }
}
