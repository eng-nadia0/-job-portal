# -job-portal

Job Application Tracker

A C# console application for managing companies, recruiters, jobs, candidates, and job applications. Data is kept in memory using a generic DataStore<T>.

Features

  1. Company Management 
  2. Company Approval (Admin) 
  3. Recruiter Management 
  4. Job Management 
  5. Candidate Management 
  6. Application Workflow
  7. Event Notifications



.Project Structure

JobApplicationTracker/
├── Data/
│   └── DataStore.cs
├── Events/
│   ├── CompanyApprovedEventArgs.cs
│   ├── ApplicationSubmittedEventArgs.cs
│   └── ApplicationStatusChangedEventArgs.cs
├── Models/
│   ├── IEntity.cs
│   ├── Company.cs
│   ├── Recruiter.cs
│   ├── Job.cs
│   ├── Candidate.cs
│   └── Application.cs
├── Services/
│   ├── CompanyService.cs
│   ├── RecruiterService.cs
│   ├── JobService.cs
│   ├── CandidateService.cs
│   └── ApplicationService.cs
└── Program.cs