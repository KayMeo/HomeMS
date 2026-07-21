CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- ========================================================================
-- 1. Core Users Table
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL DEFAULT '',
    "PasswordHash" VARCHAR(255) NOT NULL,
    "Email" VARCHAR(150) NOT NULL UNIQUE,
    "Cccd" VARCHAR(50) NOT NULL DEFAULT '',
    "Phone" VARCHAR(50) NOT NULL DEFAULT '',
    "Dob" TIMESTAMP NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- ========================================================================
-- 2. Properties (Managed by Landlords)
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Properties" (
    "Id" SERIAL PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL,
    "Address" VARCHAR(255) NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Active', -- trạng thái tài sản, KHÔNG phải trạng thái thuê
    "OwnerId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "ManagerId" UUID NULL REFERENCES "Users"("Id") ON DELETE SET NULL
);

-- ========================================================================
-- 3. Rooms Table
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Rooms" (
    "Id" SERIAL PRIMARY KEY,
    "PropertyId" INT NOT NULL REFERENCES "Properties"("Id") ON DELETE CASCADE,
    "RoomNumber" VARCHAR(50) NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Active' -- trạng thái vật lý phòng
);

-- ========================================================================
-- 4. Listings Table (giá thuê & việc rao cho thuê sống ở đây)
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Listings" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(), -- cần extension pgcrypto, xem note dưới

    "PropertyId" INT NULL REFERENCES "Properties"("Id") ON DELETE CASCADE,
    "RoomId" INT NULL REFERENCES "Rooms"("Id") ON DELETE CASCADE,

    "Price" DECIMAL(18,2) NOT NULL,
    "Title" VARCHAR(255) NOT NULL,
    "Description" TEXT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Active', -- Active, Suspended, Rented
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),

    -- 1 listing phải gắn với ĐÚNG MỘT trong hai: Property hoặc Room, không cả hai không để trống
    CONSTRAINT "CK_Listing_Target" CHECK (
        ("PropertyId" IS NOT NULL AND "RoomId" IS NULL)
        OR
        ("PropertyId" IS NULL AND "RoomId" IS NOT NULL)
    )
);

-- ========================================================================
-- 4. Rental Contracts / Leases
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Leases" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "PropertyId" INT NULL REFERENCES "Properties"("Id") ON DELETE CASCADE,
    "RoomId" INT NULL REFERENCES "Rooms"("Id") ON DELETE CASCADE,
    "RentPrice" DECIMAL(18,2) NOT NULL,
    "StartDate" TIMESTAMP NOT NULL,
    "EndDate" TIMESTAMP NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Active',
    CONSTRAINT "CK_Lease_PolymorphicTarget" CHECK (
        ("PropertyId" IS NOT NULL AND "RoomId" IS NULL) OR 
        ("PropertyId" IS NULL AND "RoomId" IS NOT NULL)
    )
);

-- ========================================================================
-- 5. Occupants Table (Thành viên ở cùng phòng)
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Occupants" (
    "Id" UUID PRIMARY KEY,
    "LeaseId" UUID NOT NULL REFERENCES "Leases"("Id") ON DELETE CASCADE,
    "Name" VARCHAR(200) NOT NULL,
    "Cccd" VARCHAR(50) NOT NULL,
    "Phone" VARCHAR(50) NOT NULL,
    "Dob" TIMESTAMP NOT NULL,
    "IsMainRenter" BOOLEAN NOT NULL DEFAULT FALSE,
    "JoinedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- ========================================================================
-- 6. Invoices & Line Items (Bản Billing)
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Invoices" (
    "Id" UUID PRIMARY KEY,
    "InvoiceNumber" VARCHAR(100) NOT NULL UNIQUE,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    "DueDate" TIMESTAMP WITH TIME ZONE NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Unpaid',
    "PaidAt" TIMESTAMP WITH TIME ZONE NULL,
    "LeaseId" UUID NOT NULL REFERENCES "Leases"("Id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "InvoiceLineItems" (
    "Id" UUID PRIMARY KEY,
    "Title" VARCHAR(255) NOT NULL,
    "Amount" DECIMAL(18,2) NOT NULL,
    "Description" TEXT NOT NULL DEFAULT '',
    "MeterBefore" DECIMAL(18,2) NULL,
    "MeterAfter" DECIMAL(18,2) NULL,
    "InvoiceId" UUID NOT NULL REFERENCES "Invoices"("Id") ON DELETE CASCADE
);

-- ========================================================================
-- 7. Marketplace Listings
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Listings" (
    "Id" UUID PRIMARY KEY,
    "PropertyId" INT NULL REFERENCES "Properties"("Id") ON DELETE CASCADE,               
    "RoomId" INT NULL REFERENCES "Rooms"("Id") ON DELETE CASCADE,                   
    "Price" DECIMAL(18,2) NOT NULL,
    "Title" VARCHAR(255) NOT NULL,
    "Description" TEXT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Active',
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "CK_Listing_PolymorphicTarget" CHECK (
        ("PropertyId" IS NOT NULL AND "RoomId" IS NULL) OR 
        ("PropertyId" IS NULL AND "RoomId" IS NOT NULL)
    )
);

-- ========================================================================
-- 8. Complaints & Reviews & Chat & IoT Devices
-- ========================================================================
CREATE TABLE IF NOT EXISTS "Complaints" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "PropertyId" INT NOT NULL REFERENCES "Properties"("Id") ON DELETE CASCADE,
    "AssignedManagerId" UUID NULL REFERENCES "Users"("Id") ON DELETE SET NULL,
    "Title" VARCHAR(200) NOT NULL,
    "Description" TEXT NOT NULL,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Pending',
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS "PropertyReviews" (
    "Id" SERIAL PRIMARY KEY,
    "PropertyId" INT NOT NULL REFERENCES "Properties"("Id") ON DELETE CASCADE,
    "TenantId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "RoomNumber" VARCHAR(50) NULL,
    "Rating" INT CHECK ("Rating" >= 1 AND "Rating" <= 5),
    "Comment" TEXT NOT NULL DEFAULT '',
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS "ChatMessages" (
    "Id" UUID PRIMARY KEY,
    "SenderId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "ReceiverId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "MessageContent" TEXT NOT NULL,
    "Timestamp" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS "Devices" (
    "Id" VARCHAR(100) PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL DEFAULT 'ESP32-Sensor-Node',
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Offline',
    "LastPing" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    "RoomId" INT NOT NULL REFERENCES "Rooms"("Id") ON DELETE CASCADE
);

-- ========================================================================
-- 9. Seed Test Accounts (Đảm bảo có trường Dob)
-- ========================================================================
INSERT INTO "Users" ("Id", "Name", "Username", "PasswordHash", "Email", "Cccd", "Phone", "Dob", "Role")
VALUES 
('a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d', 'System Admin', 'password_hash_placeholder', 'admin@safehome.vn', '000000000000', '0000000000', '2000-01-01 00:00:00', 'Admin'),
('b2c3d4e5-f6a7-8b9c-0d1e-2f3a4b5c6d7e', 'Nguyen Owner', 'password_hash_placeholder', 'owner@safehome.vn', '111111111111', '0911111111', '1985-05-05 00:00:00', 'Landlord'),
('c3d4e5f6-a7b8-9c0d-1e2f-3a4b5c6d7e8f', 'Tran Tenant', 'password_hash_placeholder', 'tenant@safehome.vn', '222222222222', '0922222222', '1998-08-08 00:00:00', 'Tenant')
ON CONFLICT ("Username") DO NOTHING;