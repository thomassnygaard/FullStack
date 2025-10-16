namespace FeedbackSystem.Shared.Abstractions.Pagination;

public abstract class PagedTemplate
{
     public int CurrentPage { get; set; }
     public int CountPerPage { get; set; }
     public int TotalPages { get; set; }
     public int TotalCount { get; set; }

     protected PagedTemplate()
     {
     }

     protected PagedTemplate(int currentPage, int countPerPage, int totalPages, int totalCount)
     {
          CurrentPage = currentPage;
          CountPerPage = countPerPage;
          TotalPages = totalPages;
          TotalCount = totalCount;
     }
}