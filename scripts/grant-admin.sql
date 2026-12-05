-- Grants the "Admin" claim to the first administrator.
-- 1) Register this email on the site and confirm it (the account must exist first).
-- 2) Change the email below, run this script against your database, then sign out and sign in again.
INSERT INTO AspNetUserClaims (UserId, ClaimType, ClaimValue)
SELECT Id, 'Admin', 'Admin' FROM AspNetUsers WHERE Email = 'admin@example.com';
