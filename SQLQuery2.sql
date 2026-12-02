UPDATE AspNetUsers SET EmailConfirmed = 1 WHERE Email = 'admin@example.com';

INSERT INTO AspNetUserClaims (UserId, ClaimType, ClaimValue)
SELECT Id, 'Admin', 'Admin' FROM AspNetUsers
WHERE Email = 'admin@example.com'
  AND NOT EXISTS (SELECT 1 FROM AspNetUserClaims c
                  WHERE c.UserId = AspNetUsers.Id AND c.ClaimType = 'Admin');