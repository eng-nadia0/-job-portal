using System;


using JobApplicationTracker.Models;
namespace JobApplicationTracker.Events;

public class ApplicationStatusChangedEventArgs : EventArgs
{
    public Application application {get;}
    public ApplicationStatus oldstatus {get;}
    public ApplicationStatus newstatus {get;}

    public ApplicationStatusChangedEventArgs(Application application,ApplicationStatus oldstatus,ApplicationStatus newstatus)
    {
        this.application=application;
        this.oldstatus=oldstatus;
        this.newstatus=newstatus;
    }

}
