type Props = {
  categories: string[];
  selected: string | null;
  onSelect: (category: string | null) => void;
};

export function CategoryFilter({ categories, selected, onSelect }: Props) {
  return (
    <div className="flex flex-wrap gap-2">
      <button
        type="button"
        onClick={() => onSelect(null)}
        className={chip(selected === null)}
      >
        Todos
      </button>
      {categories.map((c) => (
        <button
          key={c}
          type="button"
          onClick={() => onSelect(c)}
          className={chip(selected === c)}
        >
          {c}
        </button>
      ))}
    </div>
  );
}

function chip(active: boolean): string {
  return `rounded-full px-4 py-1.5 text-sm font-medium transition ${
    active
      ? 'bg-pinta-600 text-white shadow'
      : 'bg-white text-pinta-900 hover:bg-pinta-100'
  }`;
}
