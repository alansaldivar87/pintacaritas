import { http, HttpResponse } from 'msw';

export const handlers = [
  http.get('/api/catalog/products', () =>
    HttpResponse.json({
      items: [],
      total: 0,
      page: 1,
      pageSize: 24,
    }),
  ),
];
