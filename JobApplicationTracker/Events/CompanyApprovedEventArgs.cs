using System;

using JobApplicationTracker.Models;

namespace JobApplicationTracker.Events;

public class CompanyApprovedEventArgs : EventArgs
{
    public Company Company { get; }

    public CompanyApprovedEventArgs(Company company)
    {
        Company = company;
    }
}