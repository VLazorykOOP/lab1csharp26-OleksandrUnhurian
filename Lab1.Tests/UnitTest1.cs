using Xunit;


public class ProgramTests
{
    [Fact]
    public void SquareAreaByPerimeter_Correct()
    {
        double result = Program.SquareAreaByPerimeter(16);
        Assert.Equal(16, result);
    }

    [Fact]
    public void MaxOfTwo_ReturnsMax()
    {
        Assert.Equal(5, Program.MaxOfTwo(5, 3));
        Assert.Equal(10, Program.MaxOfTwo(7, 10));
    }

    [Fact]
    public void CheckPoint_Inside()
    {
        string result = Program.CheckPoint(1, 0.5, 5);
        Assert.Equal("Так", result);
    }

    [Fact]
    public void CheckPoint_Outside()
    {
        string result = Program.CheckPoint(5, 5, 2);
        Assert.Equal("Ні", result);
    }

    [Fact]
    public void IsLeapYear_WorksCorrectly()
    {
        Assert.True(Program.IsLeapYear(2020));
        Assert.False(Program.IsLeapYear(1900));
        Assert.True(Program.IsLeapYear(2000));
    }

    [Fact]
    public void DaysInMonth_Correct()
    {
        Assert.Equal(31, Program.DaysInMonth(1, 2023));
        Assert.Equal(30, Program.DaysInMonth(4, 2023));
        Assert.Equal(28, Program.DaysInMonth(2, 2023));
        Assert.Equal(29, Program.DaysInMonth(2, 2024)); // високосний
    }

    [Fact]
    public void DaysLeft_Correct()
    {
        int result = Program.DaysLeft(10, 1, 2023);
        Assert.Equal(21, result);
    }

    [Fact]
    public void DaysLeft_InvalidDate()
    {
        int result = Program.DaysLeft(32, 1, 2023);
        Assert.Equal(-1, result);
    }

    [Fact]
    public void CubeOfDivision_Correct()
    {
        double result = Program.CubeOfDivision(2, 1);
        Assert.Equal(8, result);
    }

    [Fact]
    public void CubeOfDivision_DivideByZero()
    {
        double result = Program.CubeOfDivision(5, 0);
        Assert.Equal(0, result);
    }
}