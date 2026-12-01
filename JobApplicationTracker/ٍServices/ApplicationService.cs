
using JobApplicationTracker.Data;
using JobApplicationTracker.Models;
using JobApplicationTracker.Events;

namespace JobApplicationTracker.Services;

public class ApplicationService
{
    private readonly DataStore<Application> _applicationDataStore;
    private readonly DataStore<Job> _jobDataStore;
    private readonly DataStore<Candidate> _candidateDataStore;
    private readonly DataStore<Company> _CompanyDataStore;
    private readonly HashSet<(int JobId, int CandidateId)> appliedCandidates;

    public event EventHandler<ApplicationSubmittedEventArgs>? ApplicationSubmitted;
    public event EventHandler<ApplicationStatusChangedEventArgs>? ApplicationStatusChanged;
    public ApplicationService(
        DataStore<Application> applicationDataStore,
        DataStore<Job> jobDataStore,
        DataStore<Candidate> candidateDataStore, DataStore<Company> companyDataStore)
    {
        _applicationDataStore = applicationDataStore;
        _jobDataStore = jobDataStore;
        _candidateDataStore = candidateDataStore;
        _CompanyDataStore = companyDataStore;

        appliedCandidates = new HashSet<(int JobId, int CandidateId)>();
    }

    public bool AddApplication(Application application, out string message)
    {
        if (application == null)
        {
            message = "Application cannot be null.";
            return false;
        }

        var job = _jobDataStore.GetById(application.JobId);

        if (job == null)
        {
            message = "Job not found.";
            return false;
        }

        var candidate = _candidateDataStore.GetById(application.CandidateId);

        if (candidate == null)
        {
            message = "Candidate not found.";
            return false;
        }


        // M4 — Duplicate Application Protection (Full)
        if (!appliedCandidates.Add((application.JobId, application.CandidateId)))
        {
            message = "Candidate has already applied for this job.";

            return false;
        }

        // The Job's owning Company must be Approved .& Prevent unapproved companies from receiving Applications.
        var company = _CompanyDataStore.GetById(job.CompanyId);
        if (company == null || company.Status != CompanyStatus.Approved)
        {
            message = "Company unApproved";
            return false;
        }
        //The Job must be Open. 
        if (job.IsOpen == false)
        {
            message = "JOb is Closed";
            return false;
        }




        _applicationDataStore.Add(application);
        message = "Application submitted successfully.";

        //Raised after a new Application has been successfully submitted.
        EventHandler.SafeRaise(ApplicationSubmitted, this, new ApplicationSubmittedEventArgs(application, job, candidate));
        return true;
    }



    public Application? GetApplicationById(int id, out string message)
    {
        var application = _applicationDataStore.GetById(id);

        if (application == null)
        {
            message = "Application not found.";
            return null;
        }

        message = "Application found successfully.";
        return application;
    }


    public IEnumerable<Application> GetAllApplications()
    {
        return _applicationDataStore.GetAll();
    }

    public IEnumerable<Application> GetApplicationsByCandidate(int candidateId)
    {
        var result = new List<Application>();

        foreach (var application in _applicationDataStore.GetAll())
        {
            if (application.CandidateId == candidateId)
            {
                result.Add(application);
            }
        }

        return result;
    }

    public IEnumerable<Application> GetApplicationsByJob(int jobId)
    {
        var result = new List<Application>();

        foreach (var application in _applicationDataStore.GetAll())
        {
            if (application.JobId == jobId)
            {
                result.Add(application);
            }
        }

        return result;
    }

    //Raise Events only after successful operations.
    public bool ChangeStatusById(int Id, ApplicationStatus status, out String message)
    {

        var application = _applicationDataStore.GetById(Id);
        if (application == null)
        {
            message = "Application not found";
            return false;
        }

        if (application.Status == status)
        {
            message = $"Status is already {status}";
            return false;
        }
        ApplicationStatus old_status = application.Status;
        application.Status = status;
        _applicationDataStore.Update(application);
        message = $"Apllication status updated successfully from {old_status} to {status}";
        EventHandler.SafeRaise(ApplicationStatusChanged, this, new ApplicationStatusChangedEventArgs(application, old_status, status));

        return true;
    }
}
