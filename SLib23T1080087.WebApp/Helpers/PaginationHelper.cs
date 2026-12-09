namespace SLib23T1080087.WebApp.Helpers
{
    /// <summary>
    /// Tạo danh sách số trang hiển thị kèm dấu "..." khi tổng số trang lớn.
    /// </summary>
    public static class PaginationHelper
    {
        public static List<int?> BuildPageNumbers(int currentPage, int totalPages)
        {
            var pages = new List<int?>();
            if (totalPages <= 0)
                return pages;

            currentPage = Math.Clamp(currentPage, 1, totalPages);

            if (totalPages <= 7)
            {
                for (int i = 1; i <= totalPages; i++)
                {
                    pages.Add(i);
                }
                return pages;
            }

            if (currentPage <= 4)
            {
                for (int i = 1; i <= 5; i++)
                {
                    pages.Add(i);
                }
                pages.Add(null);
                pages.Add(totalPages);
                return pages;
            }

            if (currentPage >= totalPages - 3)
            {
                pages.Add(1);
                pages.Add(null);
                for (int i = totalPages - 4; i <= totalPages; i++)
                {
                    pages.Add(i);
                }
                return pages;
            }

            pages.Add(1);
            pages.Add(null);
            pages.Add(currentPage - 1);
            pages.Add(currentPage);
            pages.Add(currentPage + 1);
            pages.Add(null);
            pages.Add(totalPages);

            return pages;
        }
    }
}
