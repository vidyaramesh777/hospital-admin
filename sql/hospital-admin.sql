IF DB_ID(N'hospital_management') IS NULL
    CREATE DATABASE hospital_management;
GO
USE hospital_management;
GO

IF OBJECT_ID(N'dbo.hospital', N'U') IS NULL
CREATE TABLE dbo.hospital (
    hospital_id INT IDENTITY(1,1) PRIMARY KEY,
    hospital_name NVARCHAR(100) NOT NULL,
    address NVARCHAR(MAX) NOT NULL,
    place NVARCHAR(100) NOT NULL,
    district NVARCHAR(100) NOT NULL,
    phone NVARCHAR(20) NOT NULL,
    email NVARCHAR(100) NOT NULL,
    username NVARCHAR(50) NOT NULL,
    password NVARCHAR(255) NOT NULL
);

IF OBJECT_ID(N'dbo.department', N'U') IS NULL
CREATE TABLE dbo.department (
    department_id INT IDENTITY(1,1) PRIMARY KEY,
    hospital_id INT NULL,
    department_name NVARCHAR(100) NOT NULL,
    description NVARCHAR(1000) NULL
);

IF COL_LENGTH(N'dbo.department', N'hospital_id') IS NULL
    ALTER TABLE dbo.department ADD hospital_id INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_department_hospital')
    ALTER TABLE dbo.department ADD CONSTRAINT FK_department_hospital
        FOREIGN KEY (hospital_id) REFERENCES dbo.hospital(hospital_id);
GO
UPDATE dbo.department
SET hospital_id = (SELECT TOP (1) hospital_id FROM dbo.hospital ORDER BY hospital_id)
WHERE hospital_id IS NULL
  AND EXISTS (SELECT 1 FROM dbo.hospital);
GO

IF OBJECT_ID(N'dbo.doctor', N'U') IS NULL
CREATE TABLE dbo.doctor (
    doctor_id INT IDENTITY(1,1) PRIMARY KEY,
    department_id INT NOT NULL,
    doctor_name NVARCHAR(100) NOT NULL,
    gender NVARCHAR(20) NOT NULL,
    qualification NVARCHAR(100) NOT NULL,
    specialization NVARCHAR(100) NOT NULL,
    experience INT NOT NULL,
    consultation_fee NVARCHAR(10) NOT NULL,
    phone NVARCHAR(20) NOT NULL,
    email NVARCHAR(100) NOT NULL,
    available_details NVARCHAR(100) NULL,
    available_time NVARCHAR(100) NULL,
    username NVARCHAR(50) NOT NULL,
    password NVARCHAR(255) NOT NULL,
    CONSTRAINT FK_doctor_department FOREIGN KEY (department_id) REFERENCES department(department_id)
);

IF OBJECT_ID(N'dbo.patient', N'U') IS NULL
CREATE TABLE dbo.patient (
    patient_id INT IDENTITY(1,1) PRIMARY KEY,
    patient_name NVARCHAR(100) NOT NULL,
    gender NVARCHAR(20) NOT NULL,
    dob DATE NOT NULL,
    phone NVARCHAR(20) NOT NULL,
    email NVARCHAR(100) NOT NULL,
    address NVARCHAR(MAX) NOT NULL,
    blood_group NVARCHAR(10) NOT NULL,
    username NVARCHAR(50) NOT NULL,
    password NVARCHAR(255) NOT NULL
);

IF COL_LENGTH(N'dbo.doctor', N'password') IS NOT NULL
    ALTER TABLE dbo.doctor ALTER COLUMN password NVARCHAR(255) NOT NULL;
IF COL_LENGTH(N'dbo.patient', N'password') IS NOT NULL
    ALTER TABLE dbo.patient ALTER COLUMN password NVARCHAR(255) NOT NULL;

IF OBJECT_ID(N'dbo.appointment', N'U') IS NULL
CREATE TABLE dbo.appointment (
    appointment_id INT IDENTITY(1,1) PRIMARY KEY,
    patient_id INT NOT NULL,
    hospital_id INT NULL,
    department_id INT NOT NULL,
    doctor_id INT NOT NULL,
    appointment_date DATE NOT NULL,
    appointment_time NVARCHAR(20) NOT NULL,
    booking_date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    status NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_appointment_patient FOREIGN KEY (patient_id) REFERENCES patient(patient_id),
    CONSTRAINT FK_appointment_hospital FOREIGN KEY (hospital_id) REFERENCES hospital(hospital_id),
    CONSTRAINT FK_appointment_department FOREIGN KEY (department_id) REFERENCES department(department_id),
    CONSTRAINT FK_appointment_doctor FOREIGN KEY (doctor_id) REFERENCES doctor(doctor_id)
);

IF COL_LENGTH(N'dbo.appointment', N'hospital_id') IS NULL
    ALTER TABLE dbo.appointment ADD hospital_id INT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_appointment_hospital')
    ALTER TABLE dbo.appointment ADD CONSTRAINT FK_appointment_hospital
        FOREIGN KEY (hospital_id) REFERENCES dbo.hospital(hospital_id);
GO
UPDATE a
SET hospital_id = COALESCE(d.hospital_id, (SELECT TOP (1) hospital_id FROM dbo.hospital ORDER BY hospital_id))
FROM dbo.appointment AS a
LEFT JOIN dbo.department AS d ON d.department_id = a.department_id
WHERE a.hospital_id IS NULL;
GO

IF OBJECT_ID(N'dbo.prescription', N'U') IS NULL
CREATE TABLE dbo.prescription (
    prescription_id INT IDENTITY(1,1) PRIMARY KEY,
    appointment_id INT NOT NULL,
    patient_id INT NOT NULL,
    doctor_id INT NOT NULL,
    diagnosis NVARCHAR(MAX) NOT NULL,
    medicines NVARCHAR(MAX) NOT NULL,
    dosage NVARCHAR(MAX) NOT NULL,
    laboratory_tests NVARCHAR(MAX) NULL,
    recommendations NVARCHAR(MAX) NULL,
    prescription_date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_prescription_appointment FOREIGN KEY (appointment_id) REFERENCES appointment(appointment_id),
    CONSTRAINT FK_prescription_patient FOREIGN KEY (patient_id) REFERENCES patient(patient_id),
    CONSTRAINT FK_prescription_doctor FOREIGN KEY (doctor_id) REFERENCES doctor(doctor_id)
);

IF COL_LENGTH(N'dbo.prescription', N'recommendations') IS NULL
    ALTER TABLE dbo.prescription ADD recommendations NVARCHAR(MAX) NULL;

IF OBJECT_ID(N'dbo.staff', N'U') IS NULL
CREATE TABLE dbo.staff (
    staff_id INT IDENTITY(1,1) PRIMARY KEY,
    hospital_id INT NOT NULL,
    staff_name NVARCHAR(100) NOT NULL,
    role NVARCHAR(50) NOT NULL,
    phone NVARCHAR(20) NOT NULL,
    email NVARCHAR(100) NOT NULL,
    username NVARCHAR(50) NOT NULL,
    password NVARCHAR(255) NOT NULL,
    CONSTRAINT FK_staff_hospital FOREIGN KEY (hospital_id) REFERENCES dbo.hospital(hospital_id)
);
