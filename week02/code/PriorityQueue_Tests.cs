using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Create a queue with Bob (2), Tim (5), Sue (3). Dequeue all.
    // Expected Result: Tim, Sue, Bob
    // Defect(s) Found: 
    // 1. The for loop condition "index < _queue.Count - 1" ignored the last element in the queue.
    // 2. The Dequeue method did not actually remove the item from the queue using RemoveAt().
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Bob", 2);
        priorityQueue.Enqueue("Tim", 5);
        priorityQueue.Enqueue("Sue", 3);

        Assert.AreEqual("Tim", priorityQueue.Dequeue());
        Assert.AreEqual("Sue", priorityQueue.Dequeue());
        Assert.AreEqual("Bob", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Create a queue with identical priorities: Bob (2), Tim (2), Sue (2). Dequeue all.
    // Expected Result: Bob, Tim, Sue (FIFO applies for equal priorities)
    // Defect(s) Found: The check "_queue[index].Priority >= _queue[highPriorityIndex].Priority" used ">=" instead of ">", breaking the FIFO rule for equal priorities.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Bob", 2);
        priorityQueue.Enqueue("Tim", 2);
        priorityQueue.Enqueue("Sue", 2);

        Assert.AreEqual("Bob", priorityQueue.Dequeue());
        Assert.AreEqual("Tim", priorityQueue.Dequeue());
        Assert.AreEqual("Sue", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Try to dequeue from an empty queue.
    // Expected Result: Exception should be thrown with error message "The queue is empty."
    // Defect(s) Found: None in this specific validation. Handled correctly but testing it for coverage.
    public void TestPriorityQueue_Empty()
    {
        var priorityQueue = new PriorityQueue();

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail(
                 string.Format("Unexpected exception of type {0} caught: {1}",
                                e.GetType(), e.Message)
            );
        }
    }
}