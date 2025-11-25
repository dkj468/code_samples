

public class SelectionSortDemo
{
    public static void Main()
    {
        int[] arr = { 10, 34, 56, 1, 4, 51, 87, 36 };
        PrintArray(arr);
        SortArray(arr);
        PrintArray(arr);
        Console.ReadLine();

    }

    public static void PrintArray(int[] arr)
    {
        Console.WriteLine();
        foreach (int item in arr)
        {
            Console.Write(item + " ");
        }
    }

    public static void SortArray(int[] arr)
    {
        int selectIndex = -1;
        for (int i = 0; i < arr.Length -1; i++)
        {
            selectIndex = i;

            for(int j = i + 1 ;j < arr.Length -1 ; j++)
            {
                if (arr[j] < arr[selectIndex])
                {
                    selectIndex = j;
                }
            }
            int temp = arr[i];
            arr[i] = arr[selectIndex];
            arr[selectIndex] = temp;
        }
    }
}