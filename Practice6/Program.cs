// public interface IProduct
// {
//     int Id { get; }
//     string Name { get; }
//     decimal Price { get; }
//     Category Category { get; }
// }

// public enum Category { Electronics, Clothing, Books, Groceries }

// // 1. Create a generic repository for products
// public class ProductRepository<T> where T : class, IProduct
// {
//     private List<T> _products = new List<T>();
    
//     // TODO: Implement method to add product with validation
//     public void AddProduct(T product)
//     {

//     if (_products.Any(p => p.Id == product.Id))
//     {
//       throw new InvalidOperationException("Duplicate found");
//     }
//     if (product.Price<0)
//     {
//       throw new InvalidOperationException("Price cannot be negative");
//     }
//     if (string.IsNullOrEmpty(product.Name))
//     {
//       throw new ArgumentNullException(nameof(product.Name));
//     }
//     _products.Add(product);

//         // Rule: Product ID must be unique
//         // Rule: Price must be positive
//         // Rule: Name cannot be null or empty
//         // Add to collection if validation passes
//     }
    
//     // TODO: Create method to find products by predicate
//     public IEnumerable<T> FindProducts(Func<T, bool> predicate)
//     {

//       return _products.Where(predicate);
//         // Should return filtered products


//     }
    
//     // TODO: Calculate total inventory value
//     public decimal CalculateTotalValue()
//     {
//       decimal sum=0;

//       foreach (var item in _products)
//       {
//         sum+=item.Price;
        
//       }

//       return sum;


//         // Return sum of all product prices
//     }
// }

// // 2. Specialized electronic product
// public class ElectronicProduct : IProduct
// {
//     public int Id { get; set; }
//     public string Name { get; set; }
//     public decimal Price { get; set; }
//     public Category Category => Category.Electronics;
//     public int WarrantyMonths { get; set; }
//     public string Brand { get; set; }
// }

// // 3. Create a discounted product wrapper
// public class DiscountedProduct<T> where T : IProduct
// {
//     private T _product;
//     private decimal _discountPercentage;
    
//     public DiscountedProduct(T product, decimal discountPercentage)
//     {
      

//       if(discountPercentage>=0 && discountPercentage < 100)
//     {
//       _discountPercentage=discountPercentage;
//       _product=product;
//     }
//     else
//     {
//       throw new InvalidOperationException("Discount must betwenn0 and 100");
//     }
      
//         // TODO: Initialize with validation
//         // Discount must be between 0 and 100
//     }
    
//     // TODO: Implement calculated price with discount
//     public decimal DiscountedPrice => _product.Price * (1 - _discountPercentage / 100);
//   public override string ToString()
//   {
//     return $"{_product.Price} price   {_product.Price} discounted prize {DiscountedPrice}";
//   }

    
    
//     // TODO: Override ToString to show discount details
// }

// // 4. Inventory manager with constraints
// public class InventoryManager
// {
//     // TODO: Create method that accepts any IProduct collection
//     public void ProcessProducts<T>(IEnumerable<T> products) where T : IProduct
//     {

//       foreach (var item in products)
//       {
//         Console.WriteLine($"{item.Name} Price is {item.Price}");
//       }
//       var res=products.OrderByDescending(x=>x.Price).First();
//       Console.WriteLine($"Expensive product is {res.Name}");
      
     
//       var res1=products.GroupBy(x=>x.Category);

//       foreach (var item in res1)
//       {
//         Console.WriteLine(item.Key);
//         foreach (var item1 in item)
//         {
//           Console.WriteLine(item1.Name);
          
//         }
        
//       }

//      var res2=products.Where(p=>p.Category==Category.Electronics && p.Price>500);

//      foreach (var p in res2)
//      {
//       Console.WriteLine(new DiscountedProduct<IProduct>(p,10));
      
//      }
      
      
//         // a) Print all product names and prices
//         // b) Find the most expensive product
//         // c) Group products by category
//         // d) Apply 10% discount to Electronics over $500
//     }
    
//     // TODO: Implement bulk price update with delegate
//     public void UpdatePrices<T>(List<T> products, Func<T, decimal> priceAdjuster) 
//         where T : IProduct
//     {

//       foreach (var item in products)
//       {

//         try{
//           decimal  newPrice=0;
//         newPrice=priceAdjuster(item);
//         Console.WriteLine($"{item.Name} new price: {newPrice}");


//         }
//         catch(Exception ex)
//       {
//         Console.WriteLine($"Error updating {item.Name}: {ex.Message}");

        
//       }
        
//       }
//         // Apply priceAdjuster to each product
//         // Handle exceptions gracefully
//     }
// }


// class Program
// {
//     static void Main()
//     {
//         var repo = new ProductRepository<IProduct>();

//         try
//         {
//             repo.AddProduct(new ElectronicProduct { Id = 1, Name = "Laptop", Price = 800, Brand = "Dell", WarrantyMonths = 24 });
//             repo.AddProduct(new ElectronicProduct { Id = 2, Name = "Phone", Price = 600, Brand = "Samsung", WarrantyMonths = 12 });
//             repo.AddProduct(new ElectronicProduct { Id = 3, Name = "Headphones", Price = 200, Brand = "Sony", WarrantyMonths = 6 });
//             repo.AddProduct(new ElectronicProduct { Id = 4, Name = "Monitor", Price = 300, Brand = "LG", WarrantyMonths = 18 });
//             repo.AddProduct(new ElectronicProduct { Id = 5, Name = "Keyboard", Price = 50, Brand = "Logitech", WarrantyMonths = 12 });
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine(ex.Message);
//         }

//         Console.WriteLine("\nFind Products by Brand = Samsung:");

//         var samsungProducts = repo.FindProducts(p =>
//             p is ElectronicProduct e && e.Brand == "Samsung");

//         foreach (var p in samsungProducts)
//             Console.WriteLine(p.Name);

//         Console.WriteLine($"\nTotal Inventory Value: {repo.CalculateTotalValue()}");

//         var manager = new InventoryManager();

//         Console.WriteLine("\nProcessing Products:\n");
//         manager.ProcessProducts(repo.FindProducts(p => true));

//         Console.WriteLine("\nBulk Price Calculation (+10%):");

//         manager.UpdatePrices(
//             repo.FindProducts(p => true).ToList(),
//             p => p.Price * 1.10m
//         );
//     }
// }


// // 5. TEST SCENARIO: Your tasks:
// // a) Implement all TODO methods with proper error handling
// // b) Create a sample inventory with at least 5 products
// // c) Demonstrate:
// //    - Adding products with validation
// //    - Finding products by brand (for electronics)
// //    - Applying discounts
// //    - Calculating total value before/after discount
// //    - Handling a mixed collection of different product types




// public interface IStudent
// {
//     int StudentId { get; }
//     string Name { get; }
//     int Semester { get; }
// }

// public interface ICourse
// {
//     string CourseCode { get; }
//     string Title { get; }
//     int MaxCapacity { get; }
//     int Credits { get; }
// }

// // 1. Generic enrollment system
// public class EnrollmentSystem<TStudent, TCourse>
//     where TStudent : IStudent
//     where TCourse : ICourse
// {
//     private Dictionary<TCourse, List<TStudent>> _enrollments = new();
    
//     // TODO: Enroll student with constraints
//     public bool EnrollStudent(TStudent student, TCourse course)
//     {
//     if (!_enrollments.ContainsKey(course))
//     {
//       _enrollments[course]=new List<TStudent>();
//     }

      
//       if (_enrollments[course].Count >= course.MaxCapacity)
//       {
//         return false;
//       }
//       if (_enrollments[course].Contains(student))
//       {
//         return false;
//       }

//       if (course is LabCourse labCourse)
//     {
//         if (student.Semester < labCourse.RequiredSemester)
//             return false;
//     }
//       _enrollments[course].Add(student);
        
      
//         // Rules:
//         // - Course not at capacity
//         // - Student not already enrolled
//         // - Student semester >= course prerequisite (if any)
//         // - Return success/failure with reason
//     }
    
//     // TODO: Get students for course
//     public IReadOnlyList<TStudent> GetEnrolledStudents(TCourse course)
//     {

//     if (_enrollments.ContainsKey(course))
//     {
//       return _enrollments[course].AsReadOnly();
//     }

//     return new List<TStudent>().AsReadOnly();

      
//         // Return immutable list
//     }
    
//     // TODO: Get courses for student
//     public IEnumerable<TCourse> GetStudentCourses(TStudent student)
//     {

//       return _enrollments.Where(x=>x.Value.Contains(student)).Select(x=>x.Key);
//         // Return courses student is enrolled in
//     }
    
//     // TODO: Calculate student workload
//     public int CalculateStudentWorkload(TStudent student)
//     {
//       int sum=0;

//       foreach (var item in _enrollments)
//       {
//       if (item.Value.Contains(student))
//       {
//         sum+=item.Key.Credits;
//       }
        
//       }

//       return sum;
//         // Sum credits of all enrolled courses
//     }
// }

// // 2. Specialized implementations
// public class EngineeringStudent : IStudent
// {
//     public int StudentId { get; set; }
//     public string Name { get; set; }
//     public int Semester { get; set; }
//     public string Specialization { get; set; }
// }

// public class LabCourse : ICourse
// {
//     public string CourseCode { get; set; }
//     public string Title { get; set; }
//     public int MaxCapacity { get; set; }
//     public int Credits { get; set; }
//     public string LabEquipment { get; set; }
//     public int RequiredSemester { get; set; } // Prerequisite
// }

// // 3. Generic gradebook
// public class GradeBook<TStudent, TCourse>
// {
//     private Dictionary<(TStudent, TCourse), double> _grades = new();
    
//     // TODO: Add grade with validation
//     public void AddGrade(TStudent student, TCourse course, double grade)
//     {
//       if(grade<0 || grade > 100)
//     {
//       throw new InvalidOperationException("grade must between 0 and 100");

      
//     }

//     if (!_grades.ContainsKey((student, course)))
//     {
//       throw new InvalidOperationException("Student not enrolled");
//     }

//     _grades[(student,course)]=grade;
//         // Grade must be between 0 and 100
//         // Student must be enrolled in course
//     }
    
//     // TODO: Calculate GPA for student
//     public double? CalculateGPA(TStudent student)
//     {
//       double credit1=0;
//       double grade1=0;

//       foreach (var item in _grades)
//       {
//       if (item.Key.Item1.Equals(student))
//       {
//         grade1+=item.Value*item.Key.Item2.Credits;
//         credit1+=item.Key.Item2.Credits;
        
//       }
        
//       }

//       return grade1/credit1;
//         // Weighted by course credits
//         // Return null if no grades
//     }
    
//     // TODO: Find top student in course
//     public (TStudent student, double grade)? GetTopStudent(TCourse course)
//     {
//      // Return student with highest grade

//      var course1=_grades.Where(g=>g.Key.Item2.Equals(course)).OrderByDescending(g=>g.Value).First();
     
    
//         return (course1.Key.Item1, course1.Value);



//     }
// }

// // 4. TEST SCENARIO: Create a simulation
// // a) Create 3 EngineeringStudent instances
// // b) Create 2 LabCourse instances with prerequisites
// // c) Demonstrate:
// //    - Successful enrollment
// //    - Failed enrollment (capacity, prerequisite)
// //    - Grade assignment
// //    - GPA calculation
// //    - Top student per course

public interface IPatient
{
    int PatientId { get; }
    string Name { get; }
    DateTime DateOfBirth { get; }
    BloodType BloodType { get; }
}

public enum BloodType { A, B, AB, O }
public enum Condition { Stable, Critical, Recovering }

// 1. Generic patient queue with priority
public class PriorityQueue<T> where T : IPatient
{
    private SortedDictionary<int, Queue<T>> _queues = new();
    
    // TODO: Enqueue patient with priority (1=highest, 5=lowest)
    public void Enqueue(T patient, int priority)
    {

      if(!_queues.ContainsKey(priority))
      _queues[priority]=new Queue<T>();
      
    

      

     _queues[priority].Enqueue(patient);
        // Validate priority range
        // Create queue if doesn't exist for priority
    }
    
    // TODO: Dequeue highest priority patient
    public T Dequeue()
    {

      var res=_queues.OrderByDescending(x=>x.Key).Select(x=>x.Value).First();
return res.Dequeue();



        // Return patient from highest non-empty priority
        // Throw if empty
    }
    
    // TODO: Peek without removing
    public T Peek()
    {
      var res=_queues.OrderByDescending(x=>x.Key).Select(x=>x.Value).First();

      return res.Peek();
        // Look at next patient
    }
    
    // TODO: Get count by priority
    public int GetCountByPriority(int priority)
    {
    return  _queues[priority].Count;
        // Return count for specific priority
    }
}

// 2. Generic medical record
public class MedicalRecord<T> where T : IPatient
{
    private T _patient;
    private List<string> _diagnoses = new();
    private Dictionary<DateTime, string> _treatments = new();
    
    // TODO: Add diagnosis with date
    public void AddDiagnosis(string diagnosis, DateTime date)
    {
      _diagnoses.Add($"{diagnosis}_{date}");
        // Add to diagnoses list
    }
    
    // TODO: Add treatment
    public void AddTreatment(string treatment, DateTime date)
    {
      _treatments.Add(date,treatment);
        // Add to treatments dictionary
    }
    
    // TODO: Get treatment history
    public IEnumerable<KeyValuePair<DateTime, string>> GetTreatmentHistory()
    {
     return _treatments.OrderBy(x=>x.Key);
        // Return sorted by date
    }
}

// 3. Specialized patient types
public class PediatricPatient : IPatient
{
    public int PatientId { get; set; }
    public string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    public BloodType BloodType { get; set; }
    public string GuardianName { get; set; }
    public double Weight { get; set; } // in kg
}

public class GeriatricPatient : IPatient
{
    public int PatientId { get; set; }
    public string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    public BloodType BloodType { get; set; }
    public List<string> ChronicConditions { get; } = new();
    public int MobilityScore { get; set; } // 1-10
}

// 4. Generic medication system
public class MedicationSystem<T> where T : IPatient
{
    private Dictionary<T, List<(string medication, DateTime time)>> _medications = new();
    
    // TODO: Prescribe medication with dosage validation
    public void PrescribeMedication(T patient, string medication, 
        Func<T, bool> dosageValidator)
    {
    if (!dosageValidator(patient))
    {
      throw new InvalidOperationException("Dosage validation failed for this patient");
      
    }
        Console.WriteLine($"{patient} prescribed {medication}");

        // Check if dosage is valid for patient type
        // Pediatric: weight-based validation
        // Geriatric: kidney function consideration
    }
    
    // TODO: Check for drug interactions
    public bool CheckInteractions(T patient, string newMedication)
    {
    if (!_medications.ContainsKey(patient))
    {
      return false;
      
    }
    return _medications[patient].Contains(newMedication);
        // Return true if interaction with existing medications
    }
}

// 5. TEST SCENARIO: Simulate hospital workflow
// a) Create 2 PediatricPatient and 2 GeriatricPatient
// b) Add them to priority queue with different priorities
// c) Create medical records with diagnoses/treatments
// d) Prescribe medications with type-specific validation
// e) Demonstrate:
//    - Priority-based patient processing
//    - Age-specific medication validation
//    - Treatment history retrieval
//    - Drug interaction checking
