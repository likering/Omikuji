//おみくじ
string[] omikuji = new string[5];
omikuji[0] = "０大吉";
omikuji[1] = "１中吉";
omikuji[2] = "２吉";
omikuji[3] = "３凶";
omikuji[4] = "４大凶";

//string[] omikuji = { "０大吉", "１中吉", "２吉", "３凶", "４大凶" };


//各おみくじを何回引いたかを格納する配列
int[] count = new int[5];

//Randomクラスを実体化してrandが機能を参照できる
Random rand = new Random();

//for (int i = 0; i < 100; i++)
//{
//    int result = rand.Next(0, 5); //0以上5未満のランダムを取得して変数resultに代入

//    //result番目の値を配列からひっぱってきてコンソールに出す
//    Console.WriteLine(omikuji[result]);

//    count[result]++; //resultで引いた結果の番号をカウント
//}

//for (int i = 0; i < 100; i++)
//{
//    Console.WriteLine("今" + i + "回目の繰り返しです");
//}


//大吉を引くまで繰り返すループ
bool end = false;//終わりフラグ
while (!end)//endはfalseであるかどうか→成立していれば繰り返し 
{
    int result = rand.Next(0, 5);//0以上5未満のランダムを取得して変数resultに代入
    //result番目の値を配列から引っ張ってきてコンソールにだす
    Console.WriteLine(omikuji[result]);
    count[result]++;//resultで引いた結果の番号をカウント

    //もし大吉を引いていたら変数endはtrue
    if (result == 0)
    {
        end = true;
    }
}

//配列countの結果を順番に発表
for (int i = 0; i < count.Length; i++)
{
    Console.WriteLine(omikuji[i] + "は" + count[i] + "回引きました");

}

////論理型
//bool end = false;//終わりフラグ

////いつ終わりが来るかわからないループ
//while (end == false)//終わりのフラグがこない間は繰り返す
//{
//    int dice = rand.Next(1,7);//1～6をランダム
//    if (dice == 1)
//    { 
//        end = true;
//    }
//    Console.WriteLine("つづく");
//}

