

List<int> c = [1,2,3,4];


var f = c.Where(x=>x);

ReadKey();

delegate void NotifyV2(int x);


// months.Where(x=>x>2);
// months.Select(x=>x);

// Notify del = null;

// del(); // throw exception
// del.Invoke(); // throw exception

// del?.Invoke(); // if del is null dont call invoke

// SomeClass.Instance
// .AssignMethod(CustomMethod)
// .Invoke(10);

// void CustomMethod(int d)=> WriteLine($"C# Delegates {d}");

// delegate void Notify();