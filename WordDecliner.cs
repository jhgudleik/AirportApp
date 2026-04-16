using System;

public class WordDecliner
{
    // Массивы форм слов (аналогично вашему коду)
    public static readonly string[] words_n = { "пассажиров", "пассажир", "пассажира" }; // Формы именительного падежа
    public static readonly string[] words_g = { "пассажиров", "пассажира", "пассажиров" };  // Формы родительного падежа
    public static readonly string[] words_a = { "пассажиров", "пассажир", "пассажира" }; // Формы винительного падежа

    // Функция склонения (аналог Decline)
    public static string Decline(int nn, string[] word_form)
    {
        string res;
        if (nn > 100) { nn %= 100; }
        if (nn > 20) { nn %= 10; }
        if (nn == 1) { res = word_form[1]; }
        else if (nn > 1 && nn < 5)
        {
            res = word_form[2];
        }
        else
        {
            res = word_form[0];
        }
        return res;
    }

}

/*
public class WordDecliner
{
    // Массивы форм слов (сделал public, чтобы можно было использовать извне)
    public static readonly string[] pages_n = { "страниц", "страница", "страницы" }; // Формы именительного падежа
    public static readonly string[] pages_g = { "страниц", "страницы", "страниц" };  // Формы родительного падежа
    public static readonly string[] pages_a = { "страниц", "страницу", "страницы" }; // Формы винительного падежа
    public static readonly string[] sec_n = { "секунд", "секунда", "секунды" };      // Формы именительного падежа

    // Функция склонения
    public static string Decline(int nn, string[] word_form)
    {
        string res;
        if (nn > 100) { nn %= 100; }
        if (nn > 20) { nn %= 10; }
        if (nn == 1) { res = word_form[1]; }
        else if (nn > 1 && nn < 5)
        {
            res = word_form[2];
        }
        else
        {
            res = word_form[0];
        }
        return res;
    }

    // Пример использования (можно вызвать для тестирования)
    public static void TestDecline()
    {
        Console.WriteLine($"1 {Decline(1, pages_n)}");  // 1 страница
        Console.WriteLine($"2 {Decline(2, pages_n)}");  // 2 страницы
        Console.WriteLine($"5 {Decline(5, pages_n)}");  // 5 страниц
        Console.WriteLine($"21 {Decline(21, sec_n)}"); // 21 секунда
        Console.WriteLine($"25 {Decline(25, sec_n)}"); // 25 секунд
    }
}
*/