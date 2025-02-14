using AssessmentLib;
using FluentAssertions;

/// <summary>
/// Name: First Last
/// Section: A05
/// </summary>
namespace AssessmentUnitTests
{
    public class Game_Should
    {
        //TODO: Activity 1 tests
        #region Activity 1 tests
        //code your 2 test methods here

        /// <summary>
        /// Tests that all properties are set up correctly
        /// </summary>
        #endregion
        [Fact]
        public void CheckGreedyConstructor()
        {
            //setup
            string expectedhometeam = "Something";
            string epectedvisitingteam = "XYZ";
            DateTime expectedgamedate = DateTime.Today;

            //executiion
            Game sut = new Game("Something", "XYZ", DateTime.Today);

            //assertion
            sut.HomeTeam.Should().Be(expectedhometeam);
            sut.VisitingTeam.Should().Be(epectedvisitingteam);
            sut.GameDate.Should().Be(expectedgamedate);
            sut.HomeScore.Should().Be(0);
            sut.VisitingScore.Should().Be(0);

        }

        [Fact]
        public void NegativeHomeScoreThrowsArgumentException()
        {
            //setup

            //execution
            Action act = () => new Game("Something", "XYZ", DateTime.Today, -4);

            //assertion
            act.Should().Throw<ArgumentException>().WithMessage("*should be non-negative (0 or greater)*");

        }
        //TODO: Activity 2 tests
        #region Activity 2 tests
        //code your 2 test methods here

        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        public void ChangeHorsePower(int testvalues)
        {
            //execution
            Game sut = new Game("Something", "XYZ", DateTime.Today);
            sut.HomeScore = testvalues;

            //assertion
            sut.HomeScore.Should().Be(testvalues);

        }

        [Fact]
        public void ChangeGameDate()
        {
            //setup
            DateTime checkvalue = DateTime.Today.AddDays(2);
            //execution
            Game sut = new Game("Something", "XYZ", DateTime.Today);
            Action act  = () => sut.GameDate = checkvalue;
            //assertion
            act.Should().Throw<ArgumentException>().WithMessage($"*{checkvalue}*");
        }

        #endregion
    }
}
