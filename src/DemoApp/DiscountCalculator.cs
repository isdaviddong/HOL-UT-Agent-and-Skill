namespace DemoApp;

public class DiscountCalculator
{
    /// <summary>
    /// 計算折扣後價格。
    /// 規則：
    /// - price 不可小於 0
    /// - VIP 應享 20% 折扣
    /// - 一般會員若 price >= 1000，享 10% 折扣
    /// - 其他情況不打折
    /// </summary>
    public decimal GetFinalPrice(decimal price, bool isVip)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "price cannot be negative");
        }

        if (isVip)
        {
            // 故意保留 bug，方便上課 demo
            return price * 0.9m;
        }

        if (price >= 1000)
        {
            return price * 0.9m;
        }

        return price;
    }
}
