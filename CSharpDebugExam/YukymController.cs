namespace CSharpDebugExam;

public class YukymController
{
    // DateTime.Parse(_userData.value!.selectDate)
    public string NowDate = DateTime.Now.ToString("yyyy-MM-dd"); // 월의 표시그 MM이 아니라 mm으로 표시되어 분으로 나옴.

    public string NowTime = null!;

    // 1. 자시의 국 : 갑자1국 = GetTyOne()의 값
    public string GetTyA()
    {
        List<YukymTimeModel> timeDataOne = GetTimeDataOne(NowDate);

        if (timeDataOne.Count > 0)
        {
            NowTime = timeDataOne[0].Ty1;

            string month = NowDate.Substring(5, 2);
            if (month == "01" || month == "02")
            {
                return "경오1국";
            }
            else if (month == "03" || month == "04")
            {
                return "경오2국";
            }
            else if (month == "05" || month == "06")
            {
                return "경오3국";
            }
            else if (month == "07" || month == "08")
            {
                return "경오4국";
            }
            else if (month == "09" || month == "10")
            {
                return "경오5국";
            }
            else if (month == "11" || month == "12")
            {
                return "경오6국";
            }

            return NowTime;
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
        // 시간의 경우 ||로 되어있어서 첫번째 부터 무슨 시간이 들어오든 참으로 나오는 결과가 발생 따라서 &&로 변경
        // 또한 24시간이지만 구간은 10개까지만 기입 따라서 2시간씩 구분하여 12구간을 전부 사용하도록 수정
        if (nowTime.Hour >= 0 && nowTime.Hour < 2)
        {
            return timeDataOne[0].Ty1;
        }
        else if (nowTime.Hour >= 2 && nowTime.Hour < 4)
        {
            return timeDataOne[0].Ty2;
        }
        else if (nowTime.Hour >= 4 && nowTime.Hour < 7)
        {
            return timeDataOne[0].Ty3;
        }
        else if (nowTime.Hour >= 7 && nowTime.Hour < 9)
        {
            return timeDataOne[0].Ty4;
        }
        else if (nowTime.Hour >= 9 && nowTime.Hour < 11)
        {
            return timeDataOne[0].Ty5;
        }
        else if (nowTime.Hour >= 11 && nowTime.Hour < 13)
        {
            return timeDataOne[0].Ty6;
        }
        else if (nowTime.Hour >= 13 && nowTime.Hour < 15)
        {
            return timeDataOne[0].Ty7;
        }
        else if (nowTime.Hour >= 15 && nowTime.Hour < 17)
        {
            return timeDataOne[0].Ty8;
        }
        else if (nowTime.Hour >= 17 && nowTime.Hour < 19)
        {
            return timeDataOne[0].Ty9;
        }
        else if (nowTime.Hour >= 19 && nowTime.Hour < 21)
        {
            return timeDataOne[0].Ty10;
        }
        else if (nowTime.Hour >= 21 && nowTime.Hour < 23)
        {
            return timeDataOne[0].Ty11;
        }
        else if (nowTime.Hour >= 23 && nowTime.Hour < 25)
        {
            return timeDataOne[0].Ty12;
        }
            return result;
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
