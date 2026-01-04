
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace HotelBooking.WebApp.Pages.Rooms
{
	public class IndexModel : PageModel
	{
		private readonly ApiClientService _apiClient;

		public IEnumerable<RoomDto> FilteredRooms { get; private set; } = new List<RoomDto>();
		public IEnumerable<ImageDto> Images { get; set; } = new List<ImageDto>();
		public SelectList RoomTypeOptions { get; set; }

		[BindProperty(SupportsGet = true)]
		public Guid? SelectedRoomTypeId { get; set; }

		[BindProperty(SupportsGet = true)]
		public decimal? MaxPrice { get; set; }

		[BindProperty(SupportsGet = true)]
		public string RoomId { get; set; } = "";

		[BindProperty(SupportsGet = true)]
		public string RoomNumber { get; set; } = "";

		[BindProperty(SupportsGet = true)]
		public int? MinCapacity { get; set; }

		[BindProperty(SupportsGet = true)]
		public int? MaxCapacity { get; set; }

		[BindProperty(SupportsGet = true)]
		public decimal? MinPrice { get; set; }

		[BindProperty(SupportsGet = true)]
		public double? MinRating { get; set; }

		[BindProperty(SupportsGet = true)]
		public bool? IsAvailable { get; set; }

		[BindProperty(SupportsGet = true)]
		public string SortBy { get; set; } = "RoomNumber";

		[BindProperty(SupportsGet = true)]
		public string SortDirection { get; set; } = "asc";

		[BindProperty(SupportsGet = true)]
		public int PageNumber { get; set; } = 1;

		[BindProperty(SupportsGet = true)]
		public int PageSize { get; set; } = 9;

		public int TotalPages { get; set; }
		public int TotalItems { get; set; }

		public SelectList SortOptions { get; set; }
		public SelectList PageSizeOptions { get; set; }

		public IndexModel(ApiClientService apiClient) => _apiClient = apiClient;
		public decimal DbMinPrice { get; set; }
		public decimal DbMaxPrice { get; set; }

		public async Task OnGetAsync()
		{
			Images = await _apiClient.GetAllImagesAsync();

			var allRooms = await _apiClient.GetAllRoomsAsync();
			if (allRooms != null && allRooms.Any())
			{
				DbMinPrice = allRooms.Min(r => r.PricePerNight);
				DbMaxPrice = allRooms.Max(r => r.PricePerNight);
			}
			else
			{
				DbMinPrice = 0;
				DbMaxPrice = 1000;
			}
			if (!MinPrice.HasValue)
				MinPrice = DbMinPrice;
			if (!MaxPrice.HasValue)
				MaxPrice = DbMaxPrice;

			var roomTypes = await _apiClient.GetAllRoomTypesAsync() ?? new List<RoomTypeDto>();
			RoomTypeOptions = new SelectList(roomTypes, "Id", "Description");

			SortOptions = new SelectList(new[]
			{
				new { Value = "RoomNumber", Text = "Room Number" },
				new { Value = "PricePerNight", Text = "Price" },
				new { Value = "Capacity", Text = "Capacity" },
				new { Value = "AverageRating", Text = "Rating" },
				new { Value = "CreatedAt", Text = "Date Added" }
			}, "Value", "Text", SortBy);

			PageSizeOptions = new SelectList(new[]
			{
				new { Value = 6, Text = "6 per page" },
				new { Value = 9, Text = "9 per page" },
				new { Value = 12, Text = "12 per page" },
				new { Value = 18, Text = "18 per page" },
				new { Value = 36, Text = "36 per page" }
			}, "Value", "Text", PageSize);

			var filters = new List<string>();

			if (SelectedRoomTypeId.HasValue)
			{
				filters.Add($"RoomTypeId eq {SelectedRoomTypeId.Value}");
			}

			if (MaxPrice.HasValue && MaxPrice.Value < DbMaxPrice)
			{
				filters.Add($"PricePerNight le {MaxPrice.Value}");
			}

			if (MinPrice.HasValue && MinPrice.Value > DbMinPrice)
			{
				filters.Add($"PricePerNight ge {MinPrice.Value}");
			}

			if (!string.IsNullOrEmpty(RoomId))
			{
				filters.Add($"contains(tolower(RoomId), '{RoomId.ToLower()}')");
			}

			if (!string.IsNullOrEmpty(RoomNumber))
			{
				filters.Add($"contains(tolower(RoomNumber), '{RoomNumber.ToLower()}')");
			}

			if (MinCapacity.HasValue)
			{
				filters.Add($"Capacity ge {MinCapacity.Value}");
			}

			if (MaxCapacity.HasValue)
			{
				filters.Add($"Capacity le {MaxCapacity.Value}");
			}

			if (MinRating.HasValue)
			{
				filters.Add($"AverageRating ge {MinRating.Value}");
			}

			if (IsAvailable.HasValue)
			{
				filters.Add($"IsAvailable eq {IsAvailable.Value.ToString().ToLower()}");
			}

			var odataParams = new List<string>();

			if (filters.Any())
			{
				odataParams.Add($"$filter={string.Join(" and ", filters)}");
			}

			var sortDirection = SortDirection.ToLower() == "desc" ? "desc" : "asc";
			odataParams.Add($"$orderby={SortBy} {sortDirection}");

			var skip = (PageNumber - 1) * PageSize;
			odataParams.Add($"$skip={skip}");
			odataParams.Add($"$top={PageSize}");

			odataParams.Add("$count=true");

			string odataQuery = string.Join("&", odataParams);

			var result = await _apiClient.GetAllRoomsODataAsync(odataQuery);
			FilteredRooms = result ?? new List<RoomDto>();

			var allRoomsForCount = await _apiClient.GetAllRoomsODataAsync(
				filters.Any() ? $"$filter={string.Join(" and ", filters)}" : "");
			TotalItems = allRoomsForCount?.Count() ?? 0;
			TotalPages = (int)Math.Ceiling((double)TotalItems / PageSize);
		}

		public string BuildPaginationUrl(int pageNumber)
		{
			var queryParams = new List<string>();

			queryParams.Add($"PageNumber={pageNumber}");

			if (SelectedRoomTypeId.HasValue)
				queryParams.Add($"SelectedRoomTypeId={SelectedRoomTypeId.Value}");

			if (MaxPrice.HasValue)
				queryParams.Add($"MaxPrice={MaxPrice.Value}");

			if (MinPrice.HasValue)
				queryParams.Add($"MinPrice={MinPrice.Value}");

			if (!string.IsNullOrEmpty(RoomId))
				queryParams.Add($"RoomId={Uri.EscapeDataString(RoomId)}");

			if (!string.IsNullOrEmpty(RoomNumber))
				queryParams.Add($"RoomNumber={Uri.EscapeDataString(RoomNumber)}");

			if (MinCapacity.HasValue)
				queryParams.Add($"MinCapacity={MinCapacity.Value}");

			if (MaxCapacity.HasValue)
				queryParams.Add($"MaxCapacity={MaxCapacity.Value}");

			if (MinRating.HasValue)
				queryParams.Add($"MinRating={MinRating.Value}");

			if (IsAvailable.HasValue)
				queryParams.Add($"IsAvailable={IsAvailable.Value}");

			if (!string.IsNullOrEmpty(SortBy))
				queryParams.Add($"SortBy={Uri.EscapeDataString(SortBy)}");

			if (!string.IsNullOrEmpty(SortDirection))
				queryParams.Add($"SortDirection={Uri.EscapeDataString(SortDirection)}");

			if (PageSize != 9)
				queryParams.Add($"PageSize={PageSize}");

			return "?" + string.Join("&", queryParams);
		}

		public IActionResult OnPostClearFilters()
		{
			return RedirectToPage("/Rooms/Index");
		}

		public string FormatVND(decimal amount)
		{
			return amount.ToString("N0") + " VND";
		}
	}
}