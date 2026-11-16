#region 1. E-mail ünvanının yoxlanılması
// İstifadəçidən e-mail ünvanı daxil etməsini istəyin. Ünvanın @ simvolunu ehtiva etdiyini və .com ilə bitdiyini yoxlayın.
void CheckValidEmail()
{
    bool isFinish = false;
    while (!isFinish)
    {
        Console.Write("E-mail ünvanınızı daxil edin: ");
        string email = Console.ReadLine();

        if (!string.IsNullOrEmpty(email) && email.EndsWith(".com") && email.Contains('@'))
        {
            isFinish = true;
            Console.WriteLine("E-mail ünvanınız etibarlıdır.");
            isFinish = true;
        }
        else
        {
            Console.WriteLine("Düzgün daxil edin.");
        }
    }
}
//CheckValidEmail();
#endregion

#region 2. Cümlədə müəyyən sözün dəyişdirilməsi
// İstifadəçidən cümlə və dəyişdiriləcək söz daxil etməsini istəyin. Həmin sözün bütün uyğun hissələrini başqa sözlə əvəz edin.
void ReplaceWord()
{
    bool isLoop = true;
    string oldWord = "";
    Console.Write("Ürəyiniz istəyən 1 cümlə yazın: ");
    string sentence = Console.ReadLine();
    while (isLoop)
    {
        Console.Write("Hansı sözü dəyişdirmək istəyirsinizsə onu yazın: ");
        oldWord = Console.ReadLine();
        if (!sentence.Contains(oldWord))
        {
            Console.WriteLine("Cümlədə istifadə olunan sözü yazın.");
        }
        else isLoop = false;
    }
    Console.Write("Nə ilə əvəzləmək istəyirsinizsə onu yazın.: ");
    string newWord = Console.ReadLine();

    sentence = sentence.Replace(oldWord, newWord);
    Console.WriteLine(sentence);
}
//ReplaceWord();
#endregion

#region 3. İstifadəçi adının yaradılması
// İstifadəçidən ad və soyad daxil etməsini istəyin. Adın ilk 3 hərfini və soyadın ilk 3 hərfini birləşdirərək kiçik hərflərlə username yaradın. Hər iki hissənin ən azı 3 simvoldan ibarət olduğunu yoxlayın.
void CreateUsername()
{
    bool isLoop = true;
    string name = "";
    string surname = "";
    
    while (isLoop)
    {
        Console.Write("Adınızı daxil edin (ən azı 3 simvol): ");
        name = Console.ReadLine();
        if (name.Trim().Length >= 3)
        {
            isLoop = false;
        }
    }
    isLoop = true;
    while (isLoop)
    {
        Console.Write("Soyadınızı daxil edin (ən azı 3 simvol): ");
        surname = Console.ReadLine();
        if (surname.Trim().Length >= 3)
        {
            isLoop = false;
        }
    }
    string username = "";
    username += name.Trim().Substring(0, 3) + surname.Trim().Substring(0, 3);
    username = username.ToLower();
    Console.WriteLine($"Sizin istifadəçi adınız: {username}");
}
//CreateUsername();
#endregion

#region 4. Massivdə təkrarlanan ədədləri müəyyən edin
// Tam ədədlərdən ibarət massiv verilir. Massivdə birdən çox rast gəlinən ədədləri tapın. Hər təkrarlanan ədəd nəticədə yalnız bir dəfə göstərilməlidir.
// Massiv: { 3, 7, 3, 9, 7, 5, 3 }
void RepeatedNumbersInArray()
{
    int[] array = { 3, 7, 3, 9, 7, 5, 3 };
    List<int> newArray = new List<int>(); // olcusunu bilmirik deye linked list istifade elemek mentiqlidi
    foreach (int num in array)
    {
        if (array.Count(x => x == num) > 1 && !newArray.Contains(num))
        {
            newArray.Add(num);
        }
    }
    foreach (int num in newArray) Console.WriteLine(num);
}
//RepeatedNumbersInArray();
#endregion

#region 5. Massivdə mənfi ədədləri sıfırlayın
// Tam ədədlərdən ibarət massiv verilir. Massivdəki bütün mənfi ədədləri 0 ilə əvəz edin və yenilənmiş massivi ekrana çıxarın.
// Massiv: { 5, -3, 8, -1, 12, -7 }
void ReplaceNegativeNumbersWithZero()
{
    int[] array = { 5, -3, 8, -1, 12, -7 };
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] < 0)
        {
            array[i] = 0;
        }
    }
    foreach (int num in array) Console.WriteLine(num);
}
//ReplaceNegativeNumbersWithZero();
#endregion

#region 6. Mətnin palindrom olub-olmadığını yoxlayın
// İstifadəçidən bir mətn daxil etməsini istəyin. Mətnin soldan sağa və sağdan sola eyni oxunub - oxunmadığını müəyyən edin. Böyük və kiçik hərfləri nəzərə almayın.

void PolindromText()
{
    Console.WriteLine("");
}

//PolindromText();
#endregion

#region 7. İki massivin eyni olub-olmadığını yoxlayın
// İki tam ədəd massivi verilir. Massivlərin element sayını və elementlərin ardıcıllığını müqayisə edin.
// Massiv 1: { 2, 4, 6, 8 }
// Massiv 2: { 2, 4, 6, 8 }

void CheckSameArrays()
{
    Console.WriteLine("");
}

//CheckSameArrays();
#endregion

#region 8. Massivdəki müsbət və mənfi ədədləri ayırın
// Tam ədədlərdən ibarət massiv verilir. Müsbət ədədləri bir massivə, mənfi ədədləri başqa massivə yerləşdirin. Sıfır heç birinə daxil edilməməlidir.
// Massiv: { -4, 8, -2, 15, 0, -7, 3 }

void SplitPositiveAndNegativeNumbers()
{
    Console.WriteLine("");
}

// SplitPositiveAndNegativeNumbers();
#endregion

#region 9. Massivdə bütün elementlərin şərtə uyğunluğunu yoxlayın
// Tam ədədlərdən ibarət massiv verilir. Bütün elementlərin müsbət olub-olmadığını yoxlayın.Əlavə olaraq massivdə ən azı bir cüt ədədin olub-olmadığını müəyyən edin.
// Massiv: { 3, 7, 12, 5, 9 }
void CheckPositiveNumbersAndEvenExists()
{
    Console.WriteLine("");
}

//CheckPositiveNumbersAndEvenExists();
#endregion
