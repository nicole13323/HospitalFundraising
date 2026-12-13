Hospital Fundraising Management System | Page 1
Hospital Fundraising Management System
ASP.NET Core MVC project report
Student name Iradukunda Nicole Student ID 28037
Group D Database PostgreSQL (hospital_fundraising_db)
1. Problem and Objectives
Hospitals in Rwanda often depend on donations for equipment and facilities, but gifts are commonly tracked
in notebooks or scattered spreadsheets. Staff then struggle to see how much each appeal has raised, who has
given, and whether a payment was recorded twice. This project is a web application that lets a hospital
fundraising office manage this information in one database. Intended users are fundraising officers, who
record and update data, and hospital management, who review progress and analytics. Objectives:
1. record fundraising campaigns with targets and dates
2. register donors
3. record each donation against a campaign and donor with a unique reference number
4. reject invalid or duplicate data
5. show dashboards and analytics so management can see progress and decide where to focus. 2. Database Design
The system uses PostgreSQL with three related tables. One campaign receives many donations and one donor
makes many donations, so Donations is the linking table. Foreign keys use ON DELETE RESTRICT, so a campaign
or donor with donations cannot be removed by accident.
Figure 1. Entity relationship diagram
Table Key fields and constraints Purpose
Campaigns PK Id; Title unique; TargetAmount > 0;
EndDate > StartDate; Status in (Active, Completed, Cancelled)
Fundraising appeals and their goals
Donors PK Id; Email unique; DonorType in
(Individual, Organization)
People and organizations who give
Donations PK Id; FK CampaignId; FK DonorId;
Amount > 0; ReferenceNumber unique
Each gift, linked to one campaign and one
donor
Hospital Fundraising Management System | Page 2
3. Application Features
The application uses ASP.NET Core MVC (.NET 10), Razor views, Entity Framework Core with the Npgsql
provider, and Bootstrap for a consistent layout and navigation menu. Entity Framework Core sends
parameterized queries, so user input is never concatenated into SQL. • Dashboard: total raised, number of donors, donations and active campaigns, progress bars and the
latest gifts. • Campaigns, Donors and Donations: each has a searchable list, a create form, an edit form and a delete
page that asks for confirmation. Success and error messages appear after every action. • Validation: required fields, length limits, email and phone formats, amount ranges, end date after start
date, no future donation dates, and no donations to completed or cancelled campaigns. • Duplicate and error handling: duplicate campaign titles, donor emails and reference numbers are
rejected with a clear message; deleting a campaign or donor that has donations is blocked. • Reports module: filterable fundraising reports with charts, tables, CSV export and printing (Section 4). 4. Fundraising Reports Module
A Reports page inside the application gives management the fundraising analytics. It is built live from the
Donations, Donors and Campaigns tables, so it changes as soon as records are added, edited or deleted. Staff
can narrow the report by date range and by campaign. Report item What it shows
Key figures Total raised, number of donations and donors, average and largest donation, and the percentage of the target reached
Monthly trend Bar chart of the value donated in each month
Payment methods Chart of the value received by Mobile Money, Bank Transfer, Cash and Card
Donation sizes Number of donations in four size bands, from under 100,000 RWF to
10,000,000 RWF and over
Donor types Individual compared with organization giving
Campaign performance Raised, target, progress bar, number of gifts and donors, and average gift for
each campaign
Top donors The five largest donors with their share of the total
Export and print Download the filtered donations as a CSV file for Excel, or print the report
If the From date is after the To date, the page shows a warning and ignores the dates. If no donation matches
the filters, it shows a clear message instead of empty charts.
Hospital Fundraising Management System | Page 3
5. Testing
Each feature is tested with valid and invalid input. # Test Expected result
1 Create a campaign with valid data Saved; appears in list; success message
2 Create a campaign with an empty title Validation message, nothing saved
3 Create a campaign ending before it starts Message: end date must be after start date
4 Add a donor with an existing email Message: email already registered
5 Add a donor with phone "abc" Phone format message
6 Record a donation with an existing reference
number
Duplicate reference message
7 Record a donation with a future date Message: date cannot be in the future
8 Donate to a Completed campaign Message: campaign cannot receive donations
9 Edit a donation amount, then reopen the list New amount shown and stored in PostgreSQL
10 Delete a donation after confirming Record removed from list and table
11 Delete a campaign that has donations Blocked with an error message
12 Add a donation, then open Reports Totals and charts include the new donation
13 Filter Reports by date range and campaign Figures and tables show only matching
donations
14 Use From date later than To date Warning shown, dates ignored
15 Click Export CSV CSV file downloads with the filtered donations
6. Conclusion
The Hospital Fundraising Management System meets the project requirements: a three-table PostgreSQL
database, a complete MVC application with create, read, update and delete for every entity, validation, duplicate handling and a fundraising reports module with analytics. Future work could add user login with
roles, receipts as PDF, and reminders for donors who give regularly.
