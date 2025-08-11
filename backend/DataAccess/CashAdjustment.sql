-- Table creation for AdjustmentTypes
CREATE TABLE AdjustmentTypes (
    AdjustmentTypeID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL,
    Sens NVARCHAR(50) NOT NULL,
    Actif BIT NOT NULL,
    CONSTRAINT CHK_AdjustmentTypes_Sens CHECK (Sens IN ('Credit', 'Debit')),
    CONSTRAINT CHK_AdjustmentTypes_Actif CHECK (Actif IN (0, 1))
);

-- Table creation for CashDesks
CREATE TABLE CashDesks (
    CashDeskID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL,
    Location NVARCHAR(255) NOT NULL,
    CONSTRAINT UQ_CashDesks_Name UNIQUE (Name)
);

-- Table creation for SlotMachines
CREATE TABLE SlotMachines (
    SlotMachineID INT PRIMARY KEY IDENTITY(1,1),
    SerialNumber NVARCHAR(255) NOT NULL,
    CashDeskID INT NOT NULL,
    FOREIGN KEY (CashDeskID) REFERENCES CashDesks(CashDeskID) ON DELETE CASCADE,
    CONSTRAINT UQ_SlotMachines_SerialNumber UNIQUE (SerialNumber)
);

-- Stored procedure to retrieve slot history
CREATE PROCEDURE GetSlotHistory
    @SlotMachineID INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM SlotMachines WHERE SlotMachineID = @SlotMachineID)
        BEGIN
            RAISERROR ('SlotMachineID does not exist.', 16, 1);
            RETURN;
        END

        SELECT 
            SlotMachineID,
            SerialNumber,
            CashDeskID
        FROM 
            SlotMachines
        WHERE 
            SlotMachineID = @SlotMachineID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

-- Stored procedure to retrieve future slots
CREATE PROCEDURE GetFutureSlots
    @CashDeskID INT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM CashDesks WHERE CashDeskID = @CashDeskID)
        BEGIN
            RAISERROR ('CashDeskID does not exist.', 16, 1);
            RETURN;
        END

        SELECT 
            SlotMachineID,
            SerialNumber,
            CashDeskID
        FROM 
            SlotMachines
        WHERE 
            CashDeskID = @CashDeskID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

-- Query to retrieve adjustment types based on Sens and Actif values
CREATE PROCEDURE GetAdjustmentTypesBySensAndActif
    @Sens NVARCHAR(50),
    @Actif BIT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM AdjustmentTypes WHERE Sens = @Sens AND Actif = @Actif)
        BEGIN
            RAISERROR ('No matching AdjustmentTypes found.', 16, 1);
            RETURN;
        END

        SELECT 
            AdjustmentTypeID,
            Name,
            Sens,
            Actif
        FROM 
            AdjustmentTypes
        WHERE 
            Sens = @Sens AND Actif = @Actif;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

-- Index creation for performance optimization
CREATE INDEX IDX_AdjustmentTypes_Sens_Actif ON AdjustmentTypes (Sens, Actif);
CREATE INDEX IDX_SlotMachines_CashDeskID ON SlotMachines (CashDeskID);
CREATE INDEX IDX_CashDesks_Location ON CashDesks (Location);