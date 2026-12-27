import { CreateProductPage } from "./components/product";
import { ViewProductPage } from "./components/product";
import { ProductListPage } from "./components/product";
import { EditProductPage } from "./components/product";
import { TripsPage } from "./components/shoppingTrips";
import { TripDetailPage } from "./components/shoppingTrips";
import { ShoppingListsPage } from "./components/shoppingLists";
import { ShoppingListDetailPage } from "./components/shoppingLists";
import { PurchaseHistoryPage } from "./components/purchaseHistory";
import { RecommendationsPage } from "./components/recommendations";
import { CategoriesPage } from "./components/categories";
import { StoresPage } from "./components/stores";
import { NotFoundPage } from "./components/NotFoundPage";

const AppRoutes = [
  {
    path: '/',
    element: <ProductListPage />
  },
  {
    path: '/products',
    element: <ProductListPage />
  },
  {
    path: '/product',
    element: <CreateProductPage />
  },
  {
    path: '/product/create',
    element: <CreateProductPage />
  },
  {
    path: '/product/:id',
    element: <ViewProductPage />
  },
  {
    path: '/product/:id/edit',
    element: <EditProductPage />
  },
  {
    path: '/shopping-lists',
    element: <ShoppingListsPage />
  },
  {
    path: '/shopping-lists/:id',
    element: <ShoppingListDetailPage />
  },
  {
    path: '/categories',
    element: <CategoriesPage />
  },
  {
    path: '/stores',
    element: <StoresPage />
  },
  {
    path: '/trips',
    element: <TripsPage />
  },
  {
    path: '/trips/:id',
    element: <TripDetailPage />
  },
  {
    path: '/purchase-history',
    element: <PurchaseHistoryPage />
  },
  {
    path: '/recommendations',
    element: <RecommendationsPage />
  },
  {
    path: '*',
    element: <NotFoundPage />
  }
];

export default AppRoutes;
