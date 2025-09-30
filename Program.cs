
VendingMachine vendingMachine = new VendingMachine();

bool programRunning = true;

while (programRunning)
{
    try
    {
        Console.Clear();
        Console.WriteLine("Привет! Спасибо, что выбираете наш вендинговый аппарат!");
        Console.WriteLine("\n Для администраторского режима нажмите на клавишу '1'");
        Console.WriteLine("\n Для обычного режима нажмите на клавишу '2'");
        Console.WriteLine("\n Для выхода из программы нажмите на клавишу '3'");
        Console.Write("\n Выберите режим: ");

        ConsoleKeyInfo k = Console.ReadKey();

        if (k.Key == ConsoleKey.D1)
        {
            bool inAdminMode = true;

            while (inAdminMode)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("\n Добро пожаловать в администраторский режим!");
                    Console.WriteLine("\n Список доступных операций:");
                    Console.WriteLine("\n Нажмите '1', чтобы посмотреть список доступных продуктов");
                    Console.WriteLine("\n Нажмите '2', чтобы пополнить список доступных продуктов");
                    Console.WriteLine("\n Нажмите '3', чтобы снять имеющиеся в автомате деньги");
                    Console.WriteLine("\n Нажмите '4', чтобы выйти из администраторского режима");
                    Console.Write("\n Выберите операцию: ");

                    ConsoleKeyInfo key_name = Console.ReadKey();

                    if (key_name.Key == ConsoleKey.D1)
                    {
                        vendingMachine.DisplayGoods();
                        Console.WriteLine("\nНажмите любую клавишу для продолжения");
                        Console.ReadKey();
                    }
                    else if (key_name.Key == ConsoleKey.D2)
                    {
                        bool addingProduct = true;
                        while (addingProduct)
                        {
                            try
                            {
                                Console.WriteLine("\n\n--- Добавление товара ---");
                                Console.WriteLine("Введите название товара, цену и количество через пробел");
                                Console.WriteLine("Или введите 'назад' для возврата в меню");
                                Console.Write("Ввод: ");

                                string? st = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(st))
                                {
                                    throw new ArgumentException("Вы ничего не ввели");
                                }

                                if (st.ToLower() == "назад")
                                {
                                    addingProduct = false;
                                    continue;
                                }

                                string[] parts = st.Split(' ');
                                if (parts.Length < 3)
                                {
                                    throw new ArgumentException("Недостаточно данных. Формат: имя цена количество");
                                }

                                string name = parts[0];

                                if (!decimal.TryParse(parts[1], out decimal price))
                                {
                                    throw new ArgumentException("Неверный формат цены");
                                }

                                if (!int.TryParse(parts[2], out int quantity))
                                {
                                    throw new ArgumentException("Неверный формат количества");
                                }

                                vendingMachine.AddGood(name.ToLower(), price, quantity);
                                Console.WriteLine($"\nТовар '{name.ToLower()}' успешно добавлен!");
                                Console.WriteLine("Нажмите '1', чтобы добавить еще товар, или любую другую клавишу для возврата в меню");

                                var choice = Console.ReadKey();
                                if (choice.Key != ConsoleKey.D1)
                                {
                                    addingProduct = false;
                                }
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"\nОшибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"\nПроизошла ошибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                        }
                    }
                    else if (key_name.Key == ConsoleKey.D3)
                    {
                        bool withdrawingMoney = true;
                        while (withdrawingMoney)
                        {
                            try
                            {
                                Console.WriteLine("\n\n--- Снятие денег ---");
                                Console.WriteLine($"На данный момент для снятия доступно:");
                                vendingMachine.Money();
                                Console.WriteLine("Введите сумму для снятия");
                                Console.WriteLine("Или введите 'назад' для возврата в меню");
                                Console.Write("Ввод: ");

                                string? money = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(money))
                                {
                                    throw new ArgumentException("Вы ничего не ввели");
                                }

                                if (money.ToLower() == "назад")
                                {
                                    withdrawingMoney = false;
                                    continue;
                                }

                                try
                                {
                                    decimal amount = Convert.ToDecimal(money);
                                    vendingMachine.GetMoney(amount);
                                    Console.WriteLine($"\nСумма {amount} успешно снята!");
                                    Console.WriteLine("Нажмите '1', чтобы снять еще деньги, или любую другую клавишу для возврата в меню");

                                    var choice = Console.ReadKey();
                                    if (choice.Key != ConsoleKey.D1)
                                    {
                                        withdrawingMoney = false;
                                    }
                                }
                                catch (FormatException)
                                {
                                    throw new ArgumentException("Неверный формат суммы");
                                }
                                catch (OverflowException)
                                {
                                    throw new ArgumentException("Сумма слишком большая");
                                }
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"\nОшибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"\nПроизошла ошибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                        }
                    }
                    else if (key_name.Key == ConsoleKey.D4)
                    {
                        Console.WriteLine("\nВыход из администраторского режима");
                        inAdminMode = false;
                    }
                    else
                    {
                        Console.WriteLine("\nНеверная команда. Пожалуйста, выберите операцию из списка.");
                        Console.WriteLine("Нажмите любую клавишу для продолжения");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nКритическая ошибка: {ex.Message}");
                    Console.WriteLine("Нажмите любую клавишу для продолжения");
                    Console.ReadKey();
                }
            }
        }
        else if (k.Key == ConsoleKey.D2)
        {
            bool inCustomerMode = true;
            while (inCustomerMode)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("\n Добро пожаловать, покупатель!");
                    Console.WriteLine("\n Список доступных операций:");
                    Console.WriteLine("\n Нажмите '1', чтобы посмотреть список доступных продуктов");
                    Console.WriteLine("\n Нажмите '2', чтобы пополнить ваш счет");
                    Console.WriteLine("\n Нажмите '3', чтобы купить товар");
                    Console.WriteLine("\n Нажмите '4', чтобы получить сдачу");
                    Console.WriteLine("\n Нажмите '5', для выхода из обычного режима");
                    Console.Write("\n Выберите операцию: ");

                    ConsoleKeyInfo key_name = Console.ReadKey();

                    if (key_name.Key == ConsoleKey.D1)
                    {
                        vendingMachine.DisplayGoods();
                        Console.WriteLine("\nНажмите любую клавишу для продолжения");
                        Console.ReadKey();
                    }
                    else if (key_name.Key == ConsoleKey.D2)
                    {
                        bool addingMoney = true;
                        while (addingMoney)
                        {
                            try
                            {
                                Console.WriteLine("\n\n--- Пополнение счета ---");
                                Console.WriteLine("На данный момент ваш баланс составляет:");
                                vendingMachine.Balance();
                                Console.WriteLine("Введите сумму для пополнения");
                                Console.WriteLine("Или введите 'назад' для возврата в меню");
                                Console.Write("Ввод: ");

                                string? money = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(money))
                                {
                                    throw new ArgumentException("Вы ничего не ввели");
                                }

                                if (money.ToLower() == "назад")
                                {
                                    addingMoney = false;
                                    continue;
                                }
                                try
                                {
                                    decimal amount = Convert.ToDecimal(money);
                                    vendingMachine.AddMoney(amount);
                                    Console.WriteLine($"\nСумма {amount} успешно добавлена!");
                                    Console.WriteLine("Нажмите '1', чтобы добавить еще деньги, или любую другую клавишу для возврата в меню");

                                    var choice = Console.ReadKey();
                                    if (choice.Key != ConsoleKey.D1)
                                    {
                                        addingMoney = false;
                                    }
                                }
                                catch (FormatException)
                                {
                                    throw new ArgumentException("Неверный формат суммы");
                                }
                                catch (OverflowException)
                                {
                                    throw new ArgumentException("Сумма слишком большая");
                                }
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"\nОшибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"\nПроизошла ошибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                        }
                    }
                    else if (key_name.Key == ConsoleKey.D3)
                    {
                        bool buying = true;
                        while (buying)
                        {
                            try
                            {
                                Console.WriteLine("\n\n--- Покупка товара ---");
                                Console.WriteLine("На данный момент ваш баланс составляет:");
                                vendingMachine.Balance();
                                Console.WriteLine("Введите название товара и количество через пробел");
                                Console.WriteLine("Или введите 'назад' для возврата в меню");
                                Console.Write("Ввод: ");

                                string? ans = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(ans))
                                {
                                    throw new ArgumentException("Вы ничего не ввели");
                                }

                                if (ans.ToLower() == "назад")
                                {
                                    buying = false;
                                    continue;
                                }
                                try
                                {
                                    string[] parts = ans.Split(' ');
                                    if (parts.Length < 2)
                                    {
                                        throw new ArgumentException("Недостаточно данных. Формат: имя количество");
                                    }

                                    string name = parts[0];

                                    if (!int.TryParse(parts[1], out int quantity))
                                    {
                                        throw new ArgumentException("Неверный формат количества");
                                    }

                                    vendingMachine.BuyGood(name.ToLower(), quantity);
                                    Console.WriteLine($"\nТовар '{name.ToLower()}' в количетсве {quantity} шт куплен");
                                    Console.WriteLine("Нажмите '1', чтобы купить еще товар, или любую другую клавишу для возврата в меню");

                                    var choice = Console.ReadKey();
                                    if (choice.Key != ConsoleKey.D1)
                                    {
                                        buying = false;
                                    }
                                }
                                catch (ArgumentException ex)
                                {
                                    Console.WriteLine($"\nОшибка: {ex.Message}");
                                    Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"\nПроизошла ошибка: {ex.Message}");
                                    Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                                }
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"\nОшибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"\nПроизошла ошибка: {ex.Message}");
                                Console.WriteLine("Попробуйте еще раз или введите 'назад' для возврата в меню");
                            }
                        }
                    }
                    else if (key_name.Key == ConsoleKey.D4)
                    {
                        Console.WriteLine("\n\n--- Получение сдачи ---");
                        vendingMachine.GetChange();
                        Console.WriteLine("\nНажмите любую клавишу для продолжения");
                        Console.ReadKey();
                    }
                    else if (key_name.Key == ConsoleKey.D5)
                    {
                        vendingMachine.ExitCustomerMode();
                        Console.WriteLine("\nВыход из обычного режима");
                        inCustomerMode = false;
                    }
                    else
                    {
                        Console.WriteLine("\nНеверная команда. Пожалуйста, выберите операцию из списка.");
                        Console.WriteLine("Нажмите любую клавишу для продолжения");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nКритическая ошибка: {ex.Message}");
                    Console.WriteLine("Нажмите любую клавишу для продолжения");
                    Console.ReadKey();
                }
            }
        }
        else if (k.Key == ConsoleKey.D3)
        {
            Console.WriteLine("\n\nЗавершение работы программы...");
            programRunning = false;
        }
        else
        {
            Console.WriteLine("\n\nНеверная команда. Пожалуйста, выберите 1, 2 или 3.");
            Console.WriteLine("Нажмите любую клавишу для продолжения");
            Console.ReadKey();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nПроизошла критическая ошибка: {ex.Message}");
        Console.WriteLine("Нажмите любую клавишу для продолжения");
        Console.ReadKey();
    }
}

Console.WriteLine("Программа завершена. Нажмите любую клавишу для выхода...");
Console.ReadKey();


public class VendingMachine 
{
    private decimal BuyersMoney;
    private decimal MoneyAvailable;
    private Dictionary<string, (decimal Price, int Quantity)> GoodsAvailable;

    public VendingMachine(){
        GoodsAvailable = new Dictionary<string, (decimal Price, int Quantity)>();
    }

    public void AddMoney(decimal amount)
    {
        decimal[] validDenominations = { 0.01m, 0.05m, 0.1m, 0.5m, 1, 2, 5, 10, 50, 100, 200, 500, 1000, 2000, 5000 };
        if (!validDenominations.Contains(amount))
        {
            throw new ArgumentException($"Номинал {amount} руб не принимается. Допустимые номиналы: {string.Join(", ", validDenominations)} руб");
        }
        if (amount <= 0)
        {
            throw new ArgumentException("Внесенная сумма не может быть меньше 0");
        }

        BuyersMoney += amount;
        Console.WriteLine($"Внесенная сумма: {amount}руб");
        Console.WriteLine($"\nДоступные средства: {BuyersMoney}руб");
    }

    public void BuyGood(string name, int quantity)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Названиие товара не может быть пустым");
        }
        if (quantity <= 0)
        {
            throw new ArgumentException("Количество не может быть меньше 0");
        }
        if (!GoodsAvailable.ContainsKey(name))
        {
            throw new ArgumentException("Такого нет в аппарате");
        }
        if (GoodsAvailable[name].Quantity < quantity)
        {
            throw new ArgumentException("Недостаточно товаров в аппарате");
        }
        if (GoodsAvailable[name].Price * quantity > BuyersMoney)
        {
            throw new ArgumentException("Недостаточно средств");
        }

        BuyersMoney -= quantity * GoodsAvailable[name].Price;
        MoneyAvailable += quantity * GoodsAvailable[name].Price;
        var (Price, Quantity) = GoodsAvailable[name];
        GoodsAvailable[name] = (Price, Quantity - quantity);
        if (GoodsAvailable[name].Quantity == 0)
        {
            GoodsAvailable.Remove(name);
        }

        Console.WriteLine($"Оплата прошла успешно, оставшиеся средства: {BuyersMoney}руб");
    }

    public void GetChange()
    {   
        if (BuyersMoney == 0)
        {
            throw new ArgumentException("Вы не можете получить сдачу, т.к. сумма ваших доступных средств - 0 руб");
        }
        Console.WriteLine($"Ваша сдача: {BuyersMoney}руб");
        BuyersMoney = 0;
    }
    public void DisplayGoods()
    {
        if (GoodsAvailable.Count == 0)
        {
            Console.WriteLine("\n Нет доступных товаров(");
        }
        else
        {
            Console.WriteLine("\n Список доступных товаров:");
            foreach (var product in GoodsAvailable)
            {
                Console.WriteLine($"{product.Key}: {product.Value.Price} руб, {product.Value.Quantity} шт");
            }
        }
    }
    public void AddGood(string name, decimal price, int quantity) 
    { 
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Названиие товара не может быть пустым");
        }
        if (price <= 0)
        {
            throw new ArgumentException("Цена не может быть меньше 0");
        }
        if (quantity <= 0)
        {
            throw new ArgumentException("Количество не может быть меньше 0");
        }
        if (GoodsAvailable.ContainsKey(name)){
            var (Price, Quantity) = GoodsAvailable[name];
            GoodsAvailable[name] = (price, Quantity + quantity);
            Console.WriteLine($"Обновлено: {name}, цена: {price}, нынешнее количество: {Quantity + quantity}");
        }
        else
        {
            GoodsAvailable.Add(name, (price, quantity));
            Console.WriteLine($"Добавлен товар: {name}, цена: {price}, количество: {quantity}");
        }
    }
    public void GetMoney(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Значение должно быть положительным числом");
        if (amount > MoneyAvailable)
            throw new ArgumentException("Вы не можете снять больше имеющейся суммы");
        if (MoneyAvailable == 0)
        {
            throw new ArgumentException("В автомате нет доступных средств");
        }
        Console.WriteLine($"\nВы сняли: {amount}руб");
        MoneyAvailable -= amount;
        Console.WriteLine($"\nДоступные средства: {MoneyAvailable}руб");
    }
    public void Money()
    {
        Console.WriteLine($"{MoneyAvailable} руб");
    }
    public void Balance()
    {
        Console.WriteLine($"{BuyersMoney} руб");
    }
    public void ExitCustomerMode()
    {
        if (BuyersMoney > 0)
        {
            Console.WriteLine($"\nУ вас на счету осталось {BuyersMoney} руб");
            Console.WriteLine("\nНажмите '1' ,чтобы получить сдачу, или любую другую клавишу, чтобы оставить в автомате");

            var ans = Console.ReadKey();
            if (ans.Key == ConsoleKey.D1)
            {
                Console.WriteLine($"\nВы получили сдачу: {BuyersMoney} руб");
                BuyersMoney = 0;
            }
            else
            {
                MoneyAvailable += BuyersMoney;
                Console.WriteLine($"\nПри выходе переведено {BuyersMoney} руб в автомат");
                BuyersMoney = 0;
            }
        }
    }
}


