# HospitalFundraising
-- Hospital Fundraising Management System : PostgreSQL script
-- STEP 1 (pgAdmin / psql, connected to the "postgres" database), run on its own:
--     CREATE DATABASE hospital_fundraising_db;
-- STEP 2: connect to hospital_fundraising_db and run everything below.

CREATE TABLE "Campaigns" (
    "Id"           INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Title"        VARCHAR(120)  NOT NULL UNIQUE,
    "Description"  VARCHAR(1000) NOT NULL,
    "TargetAmount" NUMERIC(18,2) NOT NULL CHECK ("TargetAmount" > 0),
    "StartDate"    DATE NOT NULL,
    "EndDate"      DATE NOT NULL,
    "Status"       VARCHAR(20)   NOT NULL DEFAULT 'Active'
                   CHECK ("Status" IN ('Active','Completed','Cancelled')),
    CONSTRAINT "CK_Campaign_Dates" CHECK ("EndDate" > "StartDate")
);

CREATE TABLE "Donors" (
    "Id"        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "FullName"  VARCHAR(100) NOT NULL,
    "Email"     VARCHAR(150) NOT NULL UNIQUE,
    "Phone"     VARCHAR(20)  NOT NULL,
    "DonorType" VARCHAR(20)  NOT NULL CHECK ("DonorType" IN ('Individual','Organization')),
    "Address"   VARCHAR(200) NULL
);

CREATE TABLE "Donations" (
    "Id"              INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "CampaignId"      INT NOT NULL REFERENCES "Campaigns"("Id") ON DELETE RESTRICT,
    "DonorId"         INT NOT NULL REFERENCES "Donors"("Id")    ON DELETE RESTRICT,
    "Amount"          NUMERIC(18,2) NOT NULL CHECK ("Amount" > 0),
    "DonationDate"    DATE NOT NULL,
    "PaymentMethod"   VARCHAR(30) NOT NULL,
    "ReferenceNumber" VARCHAR(40) NOT NULL UNIQUE,
    "Notes"           VARCHAR(300) NULL
);
CREATE INDEX "IX_Donations_CampaignId" ON "Donations"("CampaignId");
CREATE INDEX "IX_Donations_DonorId"    ON "Donations"("DonorId");

-- Sample data
INSERT INTO "Campaigns" ("Title","Description","TargetAmount","StartDate","EndDate","Status") VALUES
('New Maternity Wing', 'Build and equip a 40-bed maternity wing.', 50000000, '2026-09-01', '2027-03-01', 'Active'),
('Dialysis Machines Appeal', 'Purchase 6 dialysis machines for kidney patients.', 30000000, '2026-10-01', '2027-01-31', 'Active'),
('Children Ward Renovation', 'Renovate and repaint the paediatric ward.', 12000000, '2026-01-01', '2026-06-30', 'Completed'),
('Mobile Clinic Vehicle', 'Buy an ambulance-clinic for rural outreach.', 25000000, '2026-11-01', '2027-04-30', 'Active');

INSERT INTO "Donors" ("FullName","Email","Phone","DonorType","Address") VALUES
('Aline Uwase', 'aline.uwase@example.com', '+250788111222', 'Individual', 'Kigali'),
('Jean Bosco Niyonzima', 'jb.niyonzima@example.com', '+250722333444', 'Individual', 'Huye'),
('Rwanda Health Partners Ltd', 'info@rhp.example.com', '+250788555666', 'Organization', 'Kigali'),
('Grace Mukamana', 'grace.m@example.com', '+250731777888', 'Individual', 'Musanze'),
('Hope Foundation', 'contact@hope.example.org', '+250786999000', 'Organization', 'Kigali'),
('Eric Habimana', 'eric.h@example.com', '+250725123456', 'Individual', 'Rubavu');

INSERT INTO "Donations" ("CampaignId","DonorId","Amount","DonationDate","PaymentMethod","ReferenceNumber","Notes") VALUES
(1, 1, 500000,   '2026-09-10', 'Mobile Money',  'REF-0001', 'First gift'),
(1, 3, 10000000, '2026-09-25', 'Bank Transfer', 'REF-0002', 'Corporate pledge'),
(1, 5, 5000000,  '2026-10-12', 'Bank Transfer', 'REF-0003', NULL),
(2, 2, 250000,   '2026-10-15', 'Mobile Money',  'REF-0004', NULL),
(2, 3, 8000000,  '2026-11-02', 'Bank Transfer', 'REF-0005', NULL),
(2, 4, 150000,   '2026-11-20', 'Cash',          'REF-0006', 'Church collection'),
(3, 5, 12000000, '2026-02-14', 'Bank Transfer', 'REF-0007', 'Fully funded'),
(4, 6, 300000,   '2026-11-18', 'Mobile Money',  'REF-0008', NULL),
(4, 1, 200000,   '2026-12-01', 'Card',          'REF-0009', NULL),
(1, 4, 100000,   '2026-12-05', 'Cash',          'REF-0010', NULL);
