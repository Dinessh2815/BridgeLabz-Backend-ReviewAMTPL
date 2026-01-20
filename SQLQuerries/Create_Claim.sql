CREATE TABLE Claims (
    ClaimId INT IDENTITY PRIMARY KEY,
    PolicyId INT Foreign Key (PolicyId) REFERENCES Policies(PolicyId),
    ClaimAmount DECIMAL(12,2),
    ClaimDate DATE,
    Status VARCHAR(20)
);  