using System;

using JobApplicationTracker.Models;
namespace JobApplicationTracker.Events;

public class ApplicationSubmittedEventArgs : EventArgs
{
    public Application application {get;}
    public Job job {get;}
    public Candidate candidate {get;}

    public ApplicationSubmittedEventArgs(Application application1,Job job1, Candidate candidate1)
    {
        application=application1;
        job=job1;
        candidate=candidate1;
    }

}
