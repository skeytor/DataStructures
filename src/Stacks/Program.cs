using Stacks;

string[] tests = {
    "()",
    "({[]})",
    "({[)]})",
    "({[]}",
    "({[]}}"
};

foreach (string test in tests)
{
    Console.WriteLine($"{test} is valid: {CheckBrackets(test)}");
}
Queue<int> queue = new();

static bool CheckBrackets(string str)
{
    //()
    MyStack<char> stack = new();
    Dictionary<char, char> brackets = new()
    {
        ['('] = ')',
        ['{'] = '}',
        ['['] = ']'
    };

    foreach (char bracket in str)
    {
        // If the character is an opening bracket, push it onto the stack
        if (brackets.ContainsKey(bracket))
        {
            stack.Push(bracket);
        }
        // If the character is a closing bracket, check if it matches the top of the stack
        else if (stack.Count == 0 || brackets[stack.Pop()] != bracket)
        {
            return false;
        }
    }
    return stack.Count == 0;
}