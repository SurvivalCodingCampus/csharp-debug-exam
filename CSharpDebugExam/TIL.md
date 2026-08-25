# Day 01 TIL

- 이름: `<장종민>`
- 작성일: `<2026-08-25>`

## 1. 오늘 막힌 부분 또는 내린 판단

`<디버깅의 점프 기능이 라이브러리 함수로 이동함>`

## 2. 수정 전과 수정 후

### 수정 전

```csharp
namespace CSharpDebugExam;

public class YukymController
{
    // DateTime.Parse(_userData.value!.selectDate)
    public string NowDate = DateTime.Now.ToString("yyyy-mm-dd");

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
        if (nowTime.Hour >= 0 || nowTime.Hour < 2)
        {
            return timeDataOne[0].Ty1;
        }
        else if (nowTime.Hour >= 4 || nowTime.Hour < 6)
        {
            return timeDataOne[0].Ty2;
        }
        else if (nowTime.Hour >= 6 || nowTime.Hour < 8)
        {
            return timeDataOne[0].Ty3;
        }
        else if (nowTime.Hour >= 8 || nowTime.Hour < 10)
        {
            return timeDataOne[0].Ty4;
        }
        else if (nowTime.Hour >= 10 || nowTime.Hour < 12)
        {
            return timeDataOne[0].Ty5;
        }
        else if (nowTime.Hour >= 12 || nowTime.Hour < 14)
        {
            return timeDataOne[0].Ty6;
        }
        else if (nowTime.Hour >= 16 || nowTime.Hour < 18)
        {
            return timeDataOne[0].Ty7;
        }
        else if (nowTime.Hour >= 18 || nowTime.Hour < 20)
        {
            return timeDataOne[0].Ty8;
        }
        else if (nowTime.Hour >= 20 || nowTime.Hour < 22)
        {
            return timeDataOne[0].Ty9;
        }
        else if (nowTime.Hour >= 22 || nowTime.Hour < 24)
        {
            return timeDataOne[0].Ty10;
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
```

### 수정 후

```csharp
namespace CSharpDebugExam;

public class YukymController
{
    // DateTime.Parse(_userData.value!.selectDate)
    
    // mm 은 분 이고, MM 이 월이다
    // yyyy-MM-dd 로 수정해야 함
    public string NowDate = DateTime.Now.ToString("yyyy-MM-dd");

    public string NowTime = null!;

    // 1. 자시의 국 : 갑자1국 = GetTyOne()의 값
    public string GetTyA()
    {
        // 현재 날짜 시간 확인
        Console.WriteLine(NowDate); 
        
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
        
        // 시간도 확인
        Console.WriteLine(nowTime);
        
        // 첫번째 조건에 무조건 걸린 걸 확인
        // ||를 사용하면 둘 중 하나만 True여도 True 가 됨
        // 시간 범위를 확인하려면 두 조건이 모두 True 여야 하므로 && 를 사용해야 함
        
        if (nowTime.Hour >= 0 && nowTime.Hour < 2)
        {
            return timeDataOne[0].Ty1;
        }
        else if (nowTime.Hour >= 2 && nowTime.Hour < 4)
        {
            return timeDataOne[0].Ty2;
        }
        else if (nowTime.Hour >= 4 && nowTime.Hour < 6)
        {
            return timeDataOne[0].Ty3;
        }
        else if (nowTime.Hour >= 6 && nowTime.Hour < 8)
        {
            return timeDataOne[0].Ty4;
        }
        else if (nowTime.Hour >= 8 && nowTime.Hour < 10)
        {
            return timeDataOne[0].Ty5;
        }
        else if (nowTime.Hour >= 10 && nowTime.Hour < 12)
        {
            return timeDataOne[0].Ty6;
        }
        else if (nowTime.Hour >= 12 && nowTime.Hour < 14)
        {
            return timeDataOne[0].Ty7;
        }
        else if (nowTime.Hour >= 14 && nowTime.Hour < 16)
        {
            return timeDataOne[0].Ty8;
        }
        else if (nowTime.Hour >= 16 && nowTime.Hour < 18)
        {
            return timeDataOne[0].Ty9;
        }
        else if (nowTime.Hour >= 18 && nowTime.Hour < 20)
        {
            return timeDataOne[0].Ty10;
        }
        else if (nowTime.Hour >= 20 && nowTime.Hour < 22)
        {
            return timeDataOne[0].Ty11;
        }
        else if (nowTime.Hour >= 22 && nowTime.Hour < 24)
        {
            return timeDataOne[0].Ty12;
        }

        // 디버깅 시간 오후 14시 01분에 확인
        // 2~4시, 14~16시 조건 누락
        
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

```

`<Console.WriteLine()으로 값의 변화를 확인해서 코드를 추가 및 수정>`

## 3. AI 사용 여부와 채택, 거절한 이유

- AI 사용 여부: `<사용하지 않음>`
- 채택 또는 거절한 내용: `<AI 사용 거절>`
- 판단한 이유: `<직접 Console.WriteLine() 으로 이상한 점 확인>`

## 4. 검증 결과

- 빌드: `<성공>`
- 실행 결과: `<현재시각 기준(2026-08-25 14시)(경오4국, 갑자8국 출력)>`
- 추가로 확인한 내용: `<없음>`

## 5. 아직 궁금한 점

`<디버깅 모드에 Step Into 기능을 사용하면 BreakPoint를 지정해도 라이브러리 함수에 들어가는 문제>`

## 6. 다음에 적용할 것

`<디버깅 모드에 익숙해지면 Console.WriteList()를 사용하지 않고 디버깅 모드로만 해결하고 싶음>`
