
def counting_sort(arr: list[int]) -> list[int]:
    """Sorts a list of non-negative integers using Counting Sort in O(n + k) time."""
    if not arr:
        return []

    max_val = max(arr)
    n = len(arr)
    count = [0] * (max_val + 1)
    output = [0] * n

    for num in arr:
        count[num] += 1

    for i in range(1, max_val + 1):
        count[i] += count[i - 1]

    for i in range(n - 1, -1, -1):
        val = arr[i]
        output[count[val] - 1] = val
        count[val] -= 1

    return output


def counting_sort_by_digit(arr: list[int], exp: int) -> list[int]:
    """Stable Counting Sort subroutine sorting arr according to the digit at exp (10^d)."""
    n = len(arr)
    output = [0] * n
    count = [0] * 10  

    for num in arr:
        digit = (num // exp) % 10
        count[digit] += 1

    for i in range(1, 10):
        count[i] += count[i - 1]

    for i in range(n - 1, -1, -1):
        digit = (arr[i] // exp) % 10
        output[count[digit] - 1] = arr[i]
        count[digit] -= 1

    return output


def radix_sort(arr: list[int]) -> list[int]:
    """Sorts non-negative integers from Least Significant Digit (LSD) to Most Significant Digit."""
    if not arr:
        return []

    max_val = max(arr)
    result = list(arr)
    exp = 1  

    while max_val // exp > 0:
        result = counting_sort_by_digit(result, exp)
        exp *= 10

    return result


if __name__ == "__main__":
    sample_data = [170, 45, 75, 90, 802, 24, 2]
    print("Original Array:", sample_data)
    print("Radix Sort:    ", radix_sort(sample_data))
    print("Counting Sort: ", counting_sort([4, 2, 2, 8, 3, 3, 1]))