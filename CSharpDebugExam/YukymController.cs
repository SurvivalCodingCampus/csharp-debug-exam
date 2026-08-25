namespace CSharpDebugExam;

public class YukymController
{
    // DateTime.Parse(_userData.value!.selectDate)
    public string NowDate = DateTime.Now.ToString("yyyy-MM-dd");

    public string NowTime = null!;

    // 1. 자시의 국 : 갑자1국 = GetTyOne()의 값
    public string GetTyA()
    {
        List<YukymTimeModel> timeDataOne = GetTimeDataOne(NowDate);

        if (timeDataOne.Count > 0)
        {
            NowTime = timeDataOne[0].Ty1;

            string month = NowDate.Substring(5, 2);
            switch (month)
            {
                case "01":
                case "02": return "경오1국";
                case "03":
                case "04": return "경오2국";
                case "05":
                case "06": return "경오3국";
                case "07":
                case "08": return "경오4국";
                case "09":
                case "10": return "경오5국";
                case "11":
                case "12": return "경오6국";
                default: return NowTime;
                    
            }
        }
        else
        {
            // Handle the case when the list is empty
            return "경오7국"; // Or any other appropriate action
        }
    }

    public string GetTyB()
    {
        List<YukymTimeModel> timeDataOne = GetTimeDataOne(NowDate);
        string result = timeDataOne[0].Ty12;

        DateTime nowTime = DateTime.Now;
        return nowTime.Hour switch
        {
            >= 0 and < 2 => timeDataOne[0].Ty1,
            >= 4 and < 6 => timeDataOne[0].Ty2,
            >= 6 and < 8 => timeDataOne[0].Ty3,
            >= 8 and < 10 => timeDataOne[0].Ty4,
            >= 10 and < 12 => timeDataOne[0].Ty5,
            >= 12 and < 14 => timeDataOne[0].Ty6,
            >= 16 and < 18 => timeDataOne[0].Ty7,
            >= 18 and < 20 => timeDataOne[0].Ty8,
            >= 20 and < 22 => timeDataOne[0].Ty9,
            >= 22 and < 24 => timeDataOne[0].Ty10,
            _ => result
        };
    }

    private List<YukymTimeModel> GetTimeDataOne(string nowDate)
    {
        List<YukymTimeModel> timeDataOne = [];
        for (int i = 0; i < 24; i++)
        {
            timeDataOne.Add(new YukymTimeModel());
        }

        return timeDataOne;
    }
}
