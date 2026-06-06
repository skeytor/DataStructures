namespace Recursion;

internal static class Helpers
{
    public static void MergeSort(int[] arr, int left, int right)
    {
        // We need to consider the base case at first
        if (left >= right)
        {
            return; // Base case: the array is already sorted
        }
        int mid = (left + right) / 2;
        MergeSort(arr, left, mid); // Sort the left half
        MergeSort(arr, mid + 1, right); // Sort the right half
        Merge(arr, left, mid, right); // Merge the sorted halves

        void Merge(int[] arr, int left, int mid, int right)
        {
            // build a temp array to store the merged result
            int[] temp = new int[right - left + 1];
            int i = left, j = mid + 1, k = 0;

            // While both subarrays have values, then try and merge them in sorted order
            while (i <= mid && j <= right)
            {
                if (arr[i] <= arr[j])
                {
                    temp[k++] = arr[i++];
                }
                else
                {
                    temp[k++] = arr[j++];
                }
            }

            // Add the rest of the values from the left subarray into the result
            while (i <= mid)
            {
                temp[k++] = arr[i++];
            }

            // Add the rest of the values from the right subarray into the result
            while (j <= right)
            {
                temp[k++] = arr[j++];
            }

            // Copy the merged result back to the original array
            for (int l = left; l <= right; l++)
            {
                arr[l] = temp[l - left];
            }
        }
    }

    public static int BinarySearch(int[] arr, int target, int left, int right)
    {
        if (left > right)
        {
            return -1; // Target not found
        }

        int mid = left + (right - left) / 2;
        if (arr[mid] == target)
        {
            return mid; // Target found at index mid
        }

        if (arr[mid] > target)
        {
            return BinarySearch(arr, target, left, mid - 1); // Search in the left half
        }

        return BinarySearch(arr, target, mid + 1, right); // Search in the right half
    }

    public static string ReverseString(string str)
    {
        if (string.IsNullOrEmpty(str))
        {
            return string.Empty;
        }

        return str[^1] + ReverseString(str[..^1]);
    }

    public static bool IsPalindromeRecursive(string str)
    {
        // Base case: An empty string or a single character is a palindrome
        if (str.Length is 0 or 1)
        {
            return true;
        }

        // Check if the first and last characters are the same
        if (str[0] == str[^1])
        {
            // Recursive case: check the substring excluding the first and last characters
            return IsPalindromeRecursive(str[1..^1]);
        }

        // If the first and last characters do not match, it's not a palindrome
        return false;
    }
}
