using NUnit.Framework;

public class OrderSetInMatrixTests {
    [Test]
    public void AddElement_ValidUniqueName_AddsElementAndExpandsMatrix() {
        // Arrange (Подготовка)
        OrderSetInMatrix orderSet = new();

        // Act (Действие)
        bool isAdded = orderSet.AddElement("A");

        // Assert (Проверка)
        Assert.IsTrue(isAdded);
        Assert.AreEqual(1, orderSet.Count);
        Assert.IsTrue(orderSet.ContainsElement("A"));
        Assert.AreEqual(1, orderSet.RelationMatrix.Count);
    }

    [Test]
    public void AddElement_DuplicateName_ReturnsFalse() {
        // Arrange
        OrderSetInMatrix orderSet = new();
        orderSet.AddElement("A");

        // Act
        bool isAddedAgain = orderSet.AddElement("A");

        // Assert
        Assert.IsFalse(isAddedAgain);
        Assert.AreEqual(1, orderSet.Count);
    }

    [Test]
    public void SetRelation_ValidElements_SetsSymmetricWeights() {
        // Arrange
        OrderSetInMatrix orderSet = new();
        orderSet.AddElements(new[] { "A", "B" });

        // Act
        bool isSet = orderSet.SetRelation("A", "B", 3.5f);

        // Assert
        Assert.IsTrue(isSet);
        Assert.AreEqual(3.5f, orderSet.GetRelationWeight("A", "B"));
        Assert.AreEqual(-3.5f, orderSet.GetRelationWeight("B", "A"));
    }

    [Test]
    public void SetRelation_WhenRelationAlreadyExists_ReturnsFalseAndKeepsOldWeight() {
        // Arrange
        OrderSetInMatrix orderSet = new();
        orderSet.AddElements(new[] { "A", "B" });
        orderSet.SetRelation("A", "B", 2f);

        // Act
        bool isOverwritten = orderSet.SetRelation("A", "B", 10f);

        // Assert
        Assert.IsFalse(isOverwritten);
        Assert.AreEqual(2f, orderSet.GetRelationWeight("A", "B"));
    }

    [Test]
    public void RemoveElement_ExistingElement_RemovesFromListAndShrinksMatrix() {
        // Arrange
        OrderSetInMatrix orderSet = new();
        orderSet.AddElements(new[] { "A", "B", "C" });
        orderSet.SetRelation("A", "B", 1f);

        // Act
        bool isRemoved = orderSet.RemoveElement("B");

        // Assert
        Assert.IsTrue(isRemoved);
        Assert.AreEqual(2, orderSet.Count);
        Assert.IsFalse(orderSet.ContainsElement("B"));
        Assert.AreEqual(2, orderSet.RelationMatrix.Count);
    }
}