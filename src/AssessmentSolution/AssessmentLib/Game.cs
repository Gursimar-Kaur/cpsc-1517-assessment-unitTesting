namespace AssessmentLib
{
    /// <summary>
    /// Name: First Last
    /// Section: A05
    /// </summary>
    public class Game
    {
        /*
         * This is where you will code assessment 1. Be sure to push a copy of your Activity1 code to
         * Github before starting Activity 2. Failure to do so may result in a loss of marks.
         * 
         * Commit early and commit often.
         */



        //TODO: Activity 1: Properties
        //code activity 1 properties here

        private int _HomeScore;
        private DateTime _GameDate;
        private string _HomeTeam;
        private int _VisitingScore;
        private string _VisitingTeam;

        //public string HomeTeam
        //{
        //    get { return _HomeTeam; }
        //    private set
        //    {
        //        _HomeTeam = value.Trim();
        //    }
        //}

        //public string VisitingTeam
        //{
        //    get { return _VisitingTeam; }
        //    private set
        //    {
        //        _VisitingTeam = value.Trim();
        //    }
        //}

        //public DateTime GameDate
        //{
        //    get { return _GameDate; }
        //    set
        //    {
        //        _GameDate = value;
        //    }
        //}

        //public int HomeScore
        //{
        //    get { return _HomeScore; }
        //    set { _HomeScore = value; }
        //}

        //public int VisitingScore
        //{
        //    get { return _VisitingScore; }
        //    set { _VisitingScore = value; }
        //}


        //TODO: Activity 2: Properties
        //code activity 2 properties here

        public string HomeTeam
        {
            get { return _HomeTeam; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Home Town is required.");
                }
                    _HomeTeam = value.Trim();
            }
        }

        public string VisitingTeam
        {
            get { return _VisitingTeam; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Visiting Team is required.");
                }
                    _VisitingTeam = value.Trim();
            }
        }

        public DateTime GameDate
        {
            get { return _GameDate; }
            set
            {
                if( value >= DateTime.Today.AddDays(1)){
                    throw new ArgumentException($"Date is invalid: {value}");
                }
                _GameDate = value;
            }
        }

        public int HomeScore
        {
            get { return _HomeScore; }
            set {
                if (value < 0 )
                {
                    throw new ArgumentException("The value of Homescore should be non-negative (0 or greater).");
                }
                _HomeScore = value; }
        }

        public int VisitingScore
        {
            get { return _VisitingScore; }
            set {
                if (value < 0)
                {
                    throw new ArgumentException("The value of Visiting score should be non-negative (0 or greater).");
                }
                _VisitingScore = value; }
        }


        //TODO: Activity1 and 2 Constructor
        //code constructor here
        public Game(string hometeam, string visitingteam, DateTime gamedate, int homescore = 0, int visitingscore = 0)
        {
            //if (hometeam == null || visitingteam == null)
            //{
            //    throw new ArgumentNullException("Home Town is required.");
            //}

            //if (homescore < 0 || visitingscore < 0)
            //{
            //    throw new ArgumentException("The value of Homescore and Visiting score should be non-negative (0 or greater).");
            //}
            HomeTeam = hometeam;
            VisitingTeam = visitingteam;
            GameDate = gamedate;
            HomeScore = homescore;
            VisitingScore = visitingscore;
        }


        //TODO: Activity1
        //code ToString method here
        public override string ToString()
        {
            return $"{GameDate.ToString("MM-dd-yyyy")},{HomeScore},{HomeTeam},{VisitingScore},{VisitingTeam}";
        }

    }
}
