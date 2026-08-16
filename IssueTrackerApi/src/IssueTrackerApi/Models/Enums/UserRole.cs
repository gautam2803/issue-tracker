namespace IssueTrackerApi.Models.Enums;

// RBAC roles:
// Admin     - full access, can delete issues, manage users
// Developer - can update status, assign issues to self, comment
// Reporter  - can create issues and comment, cannot change status or delete
public enum UserRole
{
    Reporter = 0,
    Developer = 1,
    Admin = 2
}
