수정 이유

1. DateTime.Now.ToString("yyyy-mm-dd")에서 소문자 mm은 분(Minute)을 의미합니다. 
    월(Month)을 가져오려면 대문자 MM을 써야 합니다.

2. timeDataOne이 null(메모리에 장바구니 자체가 없는 상태)일 때, 프로그램이 그 자리에서 튕기며 강제 종료(크래시)됩니다.

3. string month = NowDate.Substring(5, 2);일 때, 글자 수가 5~6글자이면 남은 글자 수가 부족해서 에러가 발생합니다.

4. timeDataOne의  null 및 데이터 개수 예외 처리를 추가했습니다.

5. nowTime.Hour의 구간을 나누려면 ||(OR 연산자)가 아니라 &&(AND 연산자)를 사용해야 합니다.

6. nowTime.Hour의 구간에서 2시~4시 및 14시~16시 구간이 빠져 있습니다.

7. 2시~4시 및 14시~16시 구간이 빠져 있어 Ty 속성 인덱스 미스매치를 바로 잡았습니다.

검증 결과

![검증 결과]Image/0825_과제_검증 결과.png