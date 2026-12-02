# BookGraphql

Project thực hành Phần 2 – Kỹ thuật lập trình cơ bản với GraphQL qua ví dụ BookGraphql, theo tài liệu Bài 4 REST và GraphQL, các trang 31–41.

## 1. Công nghệ

- .NET 10 / C#.
- ASP.NET Core Web API tối giản (`dotnet new web`).
- Console Client sử dụng `HttpClient`.
- Không cài gói NuGet GraphQL; tự viết bộ xử lý GraphQL mức học tập bằng Regex và resolver.

## 2. Cấu trúc

```text
BookGraphql/
├── BookGraphql.sln
├── README.md
├── requests.http
└── src/
    ├── BookGraphql.Api/
    │   ├── BookGraphql.Api.csproj
    │   └── Program.cs
    └── BookGraphql.Client/
        ├── BookGraphql.Client.csproj
        └── Program.cs
```

Hai project là hai tiến trình riêng: API Server chạy cổng 5200, Console Client gọi API qua HTTP.

## 3. Chạy trên Windows / VS Code

Cần .NET 10 SDK. Mở terminal tại thư mục `BookGraphql`:

```powershell
dotnet restore
dotnet build
```

Terminal 1 – chạy máy chủ:

```powershell
dotnet run --project src/BookGraphql.Api --urls http://localhost:5200
```

Mở `http://localhost:5200/` để xem JSON giới thiệu dịch vụ.

Terminal 2 – chạy máy khách:

```powershell
dotnet run --project src/BookGraphql.Client -- http://localhost:5200
```

## 4. Lược đồ SDL

SDL là hợp đồng mô tả dữ liệu; record C# là phần cài đặt tương ứng.

```graphql
type Book {
  id: ID!
  title: String!
  author: String!
  year: Int
  genre: String
}

type Query {
  books: [Book!]!
}
```

Trong C#, record tương ứng:

```csharp
public sealed record Book(
    int Id, string Title, string Author, int Year, string Genre);
```

Tên trường trong GraphQL dùng camelCase (`title`), thuộc tính C# dùng PascalCase (`Title`).

## 5. Dữ liệu mẫu

Dữ liệu được lưu trong bộ nhớ, không cần CSDL. Hai bản ghi đầu theo ví dụ tài liệu; ba bản ghi Web bổ sung để có thể thử bộ lọc thể loại ở bài luyện tập:

| Id | Title | Author | Year | Genre |
|---:|---|---|---:|---|
| 1 | C# in Depth | Jon Skeet | 2019 | Programming |
| 2 | Designing Data-Intensive Applications | Martin Kleppmann | 2017 | Architecture |
| 3 | Learning Web Design | Jennifer Niederst Robbins | 2018 | Web |
| 4 | HTML and CSS: Design and Build Websites | Jon Duckett | 2011 | Web |
| 5 | ASP.NET Core in Action | Andrew Lock | 2023 | Web |

## 6. Một điểm cuối GraphQL

- `GET /` trả `{ service, graphqlEndpoint }`.
- `POST /graphql` nhận JSON `{ "query": "..." }`.
- Truy vấn hợp lệ trả HTTP 200 với `data`.
- Truy vấn lỗi trả HTTP 400 với `errors`.

Truy vấn rút gọn:

```graphql
query {
  books {
    id
    title
  }
}
```

Truy vấn đầy đủ:

```graphql
query {
  books {
    id
    title
    author
    year
    genre
  }
}
```

Hình dạng JSON phụ thuộc trường được máy khách chọn. Truy vấn rút gọn chỉ trả hai khóa mỗi cuốn; truy vấn đầy đủ trả năm khóa.

## 7. 8 bước trong bài

1. Tạo solution hai project: `BookGraphql.Api` và `BookGraphql.Client`.
2. Khai báo `Book` và dữ liệu mẫu trong bộ nhớ.
3. Tạo `MapPost("/graphql")` nhận `GraphqlRequest`.
4. `ParseBookFields` dùng Regex đọc danh sách trường trong `books { ... }`.
5. `ExecuteQuery` kiểm tra 4 nấc: query rỗng; đúng dạng; trường có trong lược đồ; thực thi.
6. `ShapeBook` là resolver mức đối tượng, chỉ giữ khóa được yêu cầu.
7. Trả `GraphqlResponse`: thành công có `data`, thất bại có `errors`.
8. Console Client gửi 3 truy vấn; `requests.http` có các ca phá thử.

## 8. Phá thử

| Thao tác | Kết quả mong đợi | Giải thích |
|---|---|---|
| `{ books { Title } }` | 400, trường `Title` không hỗ trợ | Tên trường phân biệt hoa thường |
| `{ book(id: 3) { title } }` | 400, sai dạng được hỗ trợ | Bản tối giản chưa có argument |
| `{ "query": "" }` | 400, query không được rỗng | Nấc 1 ExecuteQuery |
| `GET /graphql` | 405 | Chỉ ánh xạ MapPost |
| Bỏ Content-Type JSON | 415 | Model binding cần application/json |
| Tắt máy chủ rồi chạy client | HttpRequestException | Hai tiến trình độc lập |

Chạy ít nhất 4 ca trong `requests.http`, dự đoán trước rồi ghi lại kết quả thật.

## 9. Giới hạn có chủ ý

Theo lưu ý trong tài liệu, parser học tập này chưa hiểu truy vấn lồng, argument và alias. Phần luyện tập PI 4.2 trang 47 đưa SDL mở rộng với `books(genre: String)`, `book(id: ID!)` và `Mutation.addBook`; đó là nội dung mở rộng, chưa được cài đặt trong 8 bước BookGraphql cơ bản của project này. Không xem đây là máy chủ GraphQL đầy đủ theo đặc tả.

## 10. Commit theo 8 bước

```text
Bai4 - B1: tao solution BookGraphql
Bai4 - B2: them Book va du lieu mau
Bai4 - B3: tao POST graphql
Bai4 - B4: them ParseBookFields
Bai4 - B5: them ExecuteQuery va kiem tra loi
Bai4 - B6: them ShapeBook resolver
Bai4 - B7: them GraphqlResponse
Bai4 - B8: them Console Client va requests
```
