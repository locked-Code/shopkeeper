# ShopKeeper starter (SE401 Visual Programming)

This is the project you finish and present on **Wednesday**. It already runs. You finish 13 small TODOs, add one thing of your own, and present it in 5 minutes.

The full explanations are in the **Student Notes**. This file is the short checklist.

## 1. Open it

1. Unzip this folder to `C:\SE401\`. You now have `C:\SE401\ShopKeeper\`.
2. Double-click `ShopKeeper.sln`. It opens in Visual Studio 2026.
3. Be connected to the internet the first time you build (press **Ctrl+Shift+B**). Visual Studio downloads two small packages. After that it works offline.
4. Open `ShopKeeper.Core\ShopSettings.cs` and change:
   - `ShopName` to the name of your shop
   - `DatabasePath` to `C:\SE401\Data\` + your matricule + `.db`, for example `C:\SE401\Data\UBa23E001.db`

## 2. Find your TODOs

In Visual Studio, open **View > Task List**. It lists every TODO. Double-click one to jump to it.

| When | TODO | Where | What you do |
| --- | --- | --- | --- |
| Saturday | A1 | Core\Product.cs | refuse a negative stock |
| Saturday | A2 | Core\Product.cs | stock value = price x stock |
| Saturday | A3 | Core\Product.cs | `ToString()` shows name, price and stock |
| Saturday | A4 | Core\Sale.cs | sale total = quantity x unit price |
| Saturday | P1, P2, P3 | Playground\Program.cs | add your products, test bad stock, test selling too much |
| Sunday | S1 | Desktop\MainForm.cs | Delete button with a Yes/No question |
| Sunday | S2 | Desktop\QuantityForm.cs | show the total when the quantity changes |
| Sunday | S3 | Desktop\MainForm.cs | Sell |
| Sunday | S4 | Desktop\MainForm.cs | Low stock report |
| Sunday | S5 | Desktop\MainForm.cs | Today's sales report |
| Monday | M1 | Core\ShopRepository.cs and Desktop\MainForm.cs | Restock (an UPDATE in SQL) |
| Optional | M2 | Core\ShopRepository.cs and Desktop\MainForm.cs | Best sellers report |
| Optional | Bonus | Web\Components\Pages\Home.razor | web dashboard |

Until you finish a TODO, its menu item shows "This feature is not built yet. It is TODO S3." That's normal.

## 3. Make it yours (choose one)

- Change the shop: a pharmacy, a boutique, a phone shop, a bookshop. Change `ShopName`, `Categories` (in ShopSettings.cs) and the sample products (in `AddSampleProductsIfEmpty` in ShopRepository.cs). Delete your `.db` file so the new samples are created.
- Add a payment method (Cash, MTN MoMo, Orange Money) to the sell window.
- Add a CSV export of the products so they open in Excel.
- Show the web app too, and finish the bonus dashboard.

## 4. Wednesday: your 5 minutes

| Time | What you show |
| --- | --- |
| 1 min | your shop and what you made your own |
| 2 min | add a product with an empty name (an error message, no crash); sell more than the stock (refused); sell until stock is low (warning) |
| 1 min | restock, and the low stock and today's sales reports |
| 1 min | open the code: your Restock SQL with its parameters, and the `Sell` method |

Then you answer questions about your code.

## 5. If something goes wrong

| Problem | Fix |
| --- | --- |
| First build says NU1301 or "unable to load the service index" | you have no internet. Connect and build again |
| `NotImplementedException: TODO M1` | you clicked Restock before finishing M1 in ShopRepository.cs |
| `database is locked` | close DB Browser for SQLite |
| Red error inside a `.Designer.cs` file | you deleted a method that a button still uses. Press Ctrl+Z to undo |
