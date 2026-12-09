using BankManagementSystem.Application.Common;
using BankManagementSystem.Application.Interfaces;
using BankManagementSystem.Common.Helpers;
using BankManagementSystem.Domain.Entities;
using BankManagementSystem.Domain.Enums;
using BankManagementSystem.Presentation;

namespace BankManagementSystem.Presentation.Menus;

public sealed class UsersMenu : SectionMenuBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly IMessageService _messageService;

    public UsersMenu(IAuditService auditService,
        IAuthService authService,
        IUserService userService,
        IMessageService messageService) : base(auditService)
    {
        _authService = authService;
        _userService = userService;
        _messageService = messageService;
    }

    internal Menu BuildUsersMenu()
    {
        return new Menu("Users & Messages", "Main > Users & Messages", new List<MenuItem>
        {
            new("List users (paged)", () => ShowListAsync("Users", () => _userService.ListAsync(), u => $"{u.Username} - {u.FullName} - {u.Role} - locked: {u.IsLocked}")),
            new("Add user", AddUserAsync),
            new("View user details", () => ViewEntityAsync("View User", () => _userService.ListAsync(), u => $"{u.Username} - {u.FullName} - {u.Role} - locked: {u.IsLocked}", "user", u => { System.Console.WriteLine($"Username: {u.Username}"); System.Console.WriteLine($"Full name: {u.FullName}"); System.Console.WriteLine($"Email: {u.Email ?? "-"}"); System.Console.WriteLine($"Mobile: {u.Mobile}"); System.Console.WriteLine($"Role: {u.Role}"); System.Console.WriteLine($"Locked: {u.IsLocked}"); System.Console.WriteLine($"Last login: {u.LastLoginAt:yyyy-MM-dd HH:mm}"); })),
            new("Edit user", EditUserAsync),
            new("Lock user", () => ChangeUserLockAsync(1)),
            new("Unlock user", () => ChangeUserLockAsync(2)),
            new("Change my password", ChangeMyPasswordAsync),
            new("My profile", ShowMyProfileAsync),
            new("Messages", () => RunSubmenuAsync(BuildMessagesMenu()))
        });
    }

    private async Task<bool> AddUserAsync()
    {
        ConsoleHelper.PrintHeader("Add User");
        string username = MenuHelper.ReadRequiredText("Username");
        string fullName = MenuHelper.ReadRequiredText("Full name");
        string? email = MenuHelper.ReadOptionalText("Email");
        string mobile = MenuHelper.ReadRequiredText("Mobile");
        UserRole role = MenuHelper.ReadEnum<UserRole>("Role");
        string password = MenuHelper.ReadRequiredText("Password (at least 6 characters)");
        AppUser user = new()
        {
            Username = username,
            FullName = fullName,
            Email = email,
            Mobile = mobile,
            Role = role,
            IsLocked = false
        };
        Result<AppUser> result = await _userService.CreateAsync(user, password);
        PrintResult(result, "User added.", u => $"Username: {u.Username} - Full name: {u.FullName} - Role: {u.Role}");
        return true;
    }

    private async Task<bool> EditUserAsync()
    {
        ConsoleHelper.PrintHeader("Edit User");
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        AppUser? selected = MenuHelper.PickPaged(users, u => $"{u.Username} - {u.FullName} - {u.Role} - locked: {u.IsLocked}", "user");
        if (selected is null)
        {
            return true;
        }

        string? fullName = MenuHelper.ReadOptionalText($"Full name [{selected.FullName}]");
        if (!string.IsNullOrWhiteSpace(fullName))
        {
            selected.FullName = fullName;
        }

        string? email = MenuHelper.ReadOptionalText($"Email [{selected.Email ?? string.Empty}]");
        if (email is not null)
        {
            selected.Email = email;
        }

        string? mobile = MenuHelper.ReadOptionalText($"Mobile [{selected.Mobile}]");
        if (!string.IsNullOrWhiteSpace(mobile))
        {
            selected.Mobile = mobile;
        }

        Result<AppUser> result = await _userService.UpdateAsync(selected);
        PrintResult(result, "User updated.", u => $"Username: {u.Username} - Full name: {u.FullName} - Role: {u.Role} - locked: {u.IsLocked}");
        return true;
    }

    private async Task<bool> ChangeUserLockAsync(int action)
    {
        ConsoleHelper.PrintHeader(action == 1 ? "Lock User" : "Unlock User");
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        AppUser? selected = MenuHelper.PickPaged(users, u => $"{u.Username} - {u.FullName} - {u.Role} - locked: {u.IsLocked}", "user");
        if (selected is null)
        {
            return true;
        }

        Result<AppUser> result = action == 1
            ? await _authService.LockAsync(selected.Id)
            : await _authService.UnlockAsync(selected.Id);
        PrintResult(result, action == 1 ? "User locked." : "User unlocked.", u => $"Username: {u.Username} - Full name: {u.FullName} - Role: {u.Role} - locked: {u.IsLocked}");
        return true;
    }

    private async Task<bool> ChangeMyPasswordAsync()
    {
        ConsoleHelper.PrintHeader("Change My Password");
        string oldPassword = MenuHelper.ReadRequiredText("Old password");
        string newPassword = MenuHelper.ReadRequiredText("New password (at least 6 characters)");
        Result<AppUser> result = await _authService.ChangePasswordAsync(CurrentUser.Id, oldPassword, newPassword);
        PrintResult(result, "Password changed.");
        return true;
    }

    private Task<bool> ShowMyProfileAsync()
    {
        ConsoleHelper.PrintHeader("My Profile");
        System.Console.WriteLine($"Username: {CurrentUser.Username}");
        System.Console.WriteLine($"Full name: {CurrentUser.FullName}");
        System.Console.WriteLine($"Email: {CurrentUser.Email ?? "-"}");
        System.Console.WriteLine($"Mobile: {CurrentUser.Mobile}");
        System.Console.WriteLine($"Role: {CurrentUser.Role}");
        System.Console.WriteLine($"Last login: {CurrentUser.LastLoginAt:yyyy-MM-dd HH:mm}");
        MenuHelper.Pause();
        return Task.FromResult(true);
    }

    internal Menu BuildMessagesMenu()
    {
        return new Menu("Messages", "Main > Users & Messages > Messages", new List<MenuItem>
        {
            new("List messages (paged)", () => ShowListAsync("Messages", () => _messageService.ListAsync(), m => $"{m.Subject} - read: {m.IsRead} - {m.SentAt:yyyy-MM-dd HH:mm}")),
            new("Send message", SendMessageAsync),
            new("My inbox", ShowInboxAsync),
            new("View message details", () => ViewEntityAsync("View Message", () => _messageService.ListAsync(), m => $"{m.Subject} - read: {m.IsRead} - {m.SentAt:yyyy-MM-dd HH:mm}", "message", m => { System.Console.WriteLine($"Subject: {m.Subject}"); System.Console.WriteLine($"Body: {m.Body}"); System.Console.WriteLine($"Read: {m.IsRead}"); System.Console.WriteLine($"Sent at: {m.SentAt:yyyy-MM-dd HH:mm}"); })),
            new("Mark message as read", MarkMessageReadAsync),
            new("Delete message", () => DeleteEntityAsync("Delete Message", () => _messageService.ListAsync(), m => $"{m.Subject} - read: {m.IsRead} - {m.SentAt:yyyy-MM-dd HH:mm}", "message", id => _messageService.DeleteAsync(id), "Message")),
            new("Restore message", () => RestoreEntityAsync("Restore Message", id => _messageService.RestoreAsync(id), "Message"))
        });
    }

    private async Task<bool> SendMessageAsync()
    {
        ConsoleHelper.PrintHeader("Send Message");
        IReadOnlyList<AppUser> users = await _userService.ListAsync();
        AppUser? receiver = MenuHelper.PickPaged(users, u => $"{u.Username} - {u.FullName} - {u.Role} - locked: {u.IsLocked}", "user");
        if (receiver is null)
        {
            return true;
        }

        string subject = MenuHelper.ReadRequiredText("Subject");
        string body = MenuHelper.ReadRequiredText("Body");
        Message message = new()
        {
            SenderUserId = CurrentUser.Id,
            ReceiverUserId = receiver.Id,
            Subject = subject,
            Body = body,
            IsRead = false,
            SentAt = DateTime.UtcNow
        };
        Result<Message> result = await _messageService.SendAsync(message);
        PrintResult(result, "Message sent.", m => $"Subject: {m.Subject} - To: {receiver.Username} ({receiver.FullName}) - Sent at: {m.SentAt:yyyy-MM-dd HH:mm}");
        return true;
    }

    private async Task<bool> ShowInboxAsync()
    {
        ConsoleHelper.PrintHeader("My Inbox");
        IReadOnlyList<Message> messages = await _messageService.InboxAsync(CurrentUser.Id);
        MenuHelper.BrowsePaged(messages, m => $"{m.Subject} - read: {m.IsRead} - {m.SentAt:yyyy-MM-dd HH:mm}", "My inbox");
        return true;
    }

    private async Task<bool> MarkMessageReadAsync()
    {
        ConsoleHelper.PrintHeader("Mark Message as Read");
        IReadOnlyList<Message> messages = await _messageService.ListAsync();
        Message? selected = MenuHelper.PickPaged(messages, m => $"{m.Subject} - read: {m.IsRead} - {m.SentAt:yyyy-MM-dd HH:mm}", "message");
        if (selected is null)
        {
            return true;
        }

        Result<Message> result = await _messageService.MarkAsReadAsync(selected.Id);
        PrintResult(result, "Message marked as read.", m => $"Subject: {m.Subject} - read: {m.IsRead} - Sent at: {m.SentAt:yyyy-MM-dd HH:mm}");
        return true;
    }
}
