namespace CSharpDebugExam;

public class YukymController
{
    // DateTime.Parse(_userData.value!.selectDate)
    // "yyyy-mm-dd" 에서 "mm" 은 년-월-일 이 아닌 년-분-일 을 받아오기에 "mm" 을 "MM"으로 수정함.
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
            // 기존 if-else 문을 Switch 문으로 수정하여 줄 길이를 압축함.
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

        DateTime nowTime = DateTime.Now;
        
        // 기존 if-else에서의 조건이 || 로 되어있던 점을 && 로 변경함
        // 변경 후 C# 8.0 이후로 추가되었다는 Switch 함수식을 통해 길이 압축을 시도
        return nowTime.Hour switch
        {
            >= 0 and < 2 => timeDataOne[0].Ty1,
            >= 2 and < 4 => timeDataOne[0].Ty2,
            >= 4 and < 6 => timeDataOne[0].Ty3,
            >= 6 and < 8 => timeDataOne[0].Ty4,
            >= 8 and < 10 => timeDataOne[0].Ty5,
            >= 10 and < 12 => timeDataOne[0].Ty6,
            >= 12 and < 14 => timeDataOne[0].Ty7,
            >= 14 and < 16 => timeDataOne[0].Ty8,
            >= 16 and < 18 => timeDataOne[0].Ty9,
            >= 18 and < 20 => timeDataOne[0].Ty10,
            >= 20 and < 22 => timeDataOne[0].Ty11,
            >= 22 and < 24 => timeDataOne[0].Ty12,
            _ => throw new ArgumentException("Time Exception")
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
