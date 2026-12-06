using BankManagementSystem.Common.Helpers;

namespace BankManagementSystem.Presentation;

public sealed record MenuItem(string Title, Func<Task<bool>> Handler);

public sealed class Menu
{
    private readonly string _title;
    private readonly string _breadcrumb;
    private readonly IReadOnlyList<MenuItem> _items;
    private readonly bool _isRoot;

    public Menu(string title, string breadcrumb, IReadOnlyList<MenuItem> items, bool isRoot = false)
    {
        _title = title;
        _breadcrumb = breadcrumb;
        _items = items;
        _isRoot = isRoot;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        while (true)
        {
            System.Console.WriteLine();
            System.Console.WriteLine($"=== {_breadcrumb} ===");
            for (int i = 0; i < _items.Count; i++)
            {
                System.Console.WriteLine($" {i + 1}. {_items[i].Title}");
            }

            System.Console.WriteLine(_isRoot ? " 0. Exit" : " 0. Back");
            int choice = MenuHelper.ReadChoice(_items.Count);
            if (choice == 0)
            {
                return;
            }

            try
            {
                bool stay = await _items[choice - 1].Handler();
                if (!stay)
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
                MenuHelper.Pause();
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }
        }
    }
}
