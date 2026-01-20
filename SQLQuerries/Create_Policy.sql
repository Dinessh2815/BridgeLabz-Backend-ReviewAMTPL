CREATE TABLE Policies (
    PolicyId INT IDENTITY PRIMARY KEY,
    PolicyNumber VARCHAR(50),
    CoverageAmount DECIMAL(12,2),
    StartDate DATE,
    EndDate DATE,
    Status VARCHAR(20)
);