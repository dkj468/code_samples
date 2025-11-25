class MergeSort
{
    public static void Main()
    {
        int[] arr = { 10, 34, 56, 1, 4, 51, 87, 36 };
        PrintArray(arr);
        SortArray(arr, 0, arr.Length - 1);
        PrintArray(arr);
        Console.ReadLine();

    }

    public static void SortArray(int[] arr, int left, int right)
    {
        if (left < right)
        {
            int mid = (left + right) / 2;
            SortArray(arr, left, mid);
            SortArray(arr, mid + 1, right);

            MergeSortedArray(arr, left, mid, right);
        }
    }

    public static void PrintArray(int[] arr)
    {
        Console.WriteLine();
        foreach (int item in arr)
        {
            Console.Write(item + " ");
        }
    }

    public static void MergeSortedArray(int[] arr, int left, int mid, int right)
    {
        int leftSize = (mid - left) + 1;
        int rightSize = (right - mid);

        int[] leftArr = new int[leftSize];
        int[] rightArr = new int[rightSize];

        // copy into temp arrays
        Array.Copy(arr, left, leftArr, 0, leftSize);
        Array.Copy(arr, mid + 1, rightArr, 0, rightSize);

        int i = 0;
        int j = 0;
        int k = left;

        while (i < leftSize && j < rightSize)
        {
            if (leftArr[i] < rightArr[j])
            {
                arr[k] = leftArr[i];
                i++;
                k++;
            }
            else
            {
                arr[k] = rightArr[j];
                j++;
                k++;
            }
        }

        while (i < leftSize)
        {
            arr[k] = leftArr[i];
            i++;
            k++;

        }

        while (j < rightSize)
        {
            arr[k] = rightArr[j];
            j++;
            k++;
        }
    }
}