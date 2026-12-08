import { CreateProductPage } from "./components/product";
import { ViewProductPage } from "./components/product";
import { ProductListPage } from "./components/product";
import { EditProductPage } from "./components/product";

const AppRoutes = [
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
  }
];

export default AppRoutes;
